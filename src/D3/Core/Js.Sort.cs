// JS-semantics helpers (no D3 source file): Array.prototype.sort. A line-by-line port of V8's TimSort
// (third_party/v8/builtins/array-sort.tq, itself a port of CPython's listsort), so that the result is identical to
// V8's even for inconsistent comparators (e.g. d3.ascending with NaN values), not just "some stable sort".
namespace D3Net;

internal static partial class Js
{
    /// <summary>
    /// Sorts <paramref name="list"/> in place exactly like JS <c>array.sort(compare)</c> in V8 (stable TimSort, the
    /// same comparator calls in the same order, the same result for inconsistent comparators). The comparator follows
    /// the C# <see cref="Comparison{T}"/> convention (negative / zero / positive). Every element is passed to the
    /// comparator, including nulls (use <see cref="ArraySort{T}"/> for JS's undefined-last handling).
    /// </summary>
    public static void StableSort<T>(IList<T> list, Comparison<T> compare)
    {
        ArgumentNullException.ThrowIfNull(compare);
        Func<T, T, double> f = (a, b) => compare(a, b);
        StableSort(list, f);
    }

    /// <summary>
    /// Sorts <paramref name="list"/> in place exactly like JS <c>array.sort(compare)</c> in V8 with a JS comparator
    /// returning a number (e.g. <c>(a, b) =&gt; a - b</c> or <c>d3.ascending</c>): a NaN result counts as 0
    /// (equal), as in JS. Stable; identical to V8 even for inconsistent comparators.
    /// </summary>
    public static void StableSort<T>(IList<T> list, Func<T, T, double> compare)
    {
        ArgumentNullException.ThrowIfNull(list);
        ArgumentNullException.ThrowIfNull(compare);
        int length = list.Count;
        if (length < 2) return;
        T[] work = new T[length];
        list.CopyTo(work, 0);
        new TimSort<T>(work, compare).Sort();
        for (int i = 0; i < length; i++) list[i] = work[i];
    }

    /// <summary>
    /// Full JS <c>array.sort(compare)</c>: elements for which <paramref name="isUndefined"/> returns true (JS
    /// <c>undefined</c>) are moved to the end without being passed to the comparator; the others are sorted with
    /// <paramref name="compare"/> (NaN → 0), or, when it is null, by their <see cref="ToJsString(object?)"/> values in
    /// UTF-16 code unit order (JS default sort). With <paramref name="isUndefined"/> null nothing is treated as
    /// undefined.
    /// </summary>
    public static void ArraySort<T>(IList<T> list, Func<T, T, double>? compare, Func<T, bool>? isUndefined = null)
    {
        ArgumentNullException.ThrowIfNull(list);
        var defined = new List<T>(list.Count);
        var undefined = new List<T>();
        foreach (T item in list)
        {
            if (isUndefined != null && isUndefined(item)) undefined.Add(item);
            else defined.Add(item);
        }
        if (compare != null)
        {
            StableSort(defined, compare);
        }
        else
        {
            var keyed = new List<KeyValuePair<string, T>>(defined.Count);
            foreach (T item in defined) keyed.Add(new KeyValuePair<string, T>(ToJsString(item), item));
            StableSort(keyed, (a, b) => DefaultCompare(a.Key, b.Key));
            for (int i = 0; i < keyed.Count; i++) defined[i] = keyed[i].Value;
        }
        int k = 0;
        foreach (T item in defined) list[k++] = item;
        foreach (T item in undefined) list[k++] = item;
    }

    /// <summary>
    /// JS <c>array.sort()</c> (no comparator) on numbers: sorts by <see cref="NumberToString"/> in UTF-16 code unit
    /// order, so [10, 9, 1] becomes [1, 10, 9] and NaN sorts as "NaN".
    /// </summary>
    public static void DefaultSort(IList<double> list) => ArraySort(list, null);

    /// <summary>
    /// JS <c>array.sort()</c> (no comparator) on strings: UTF-16 code unit order. C# <c>null</c> entries are treated as
    /// JS <c>undefined</c> and moved to the end (JS would sort a real <c>null</c> as the string "null").
    /// </summary>
    public static void DefaultSort(IList<string?> list) => ArraySort(list, null, s => s is null);

    /// <summary>
    /// JS <c>array.sort()</c> (no comparator) on runtime-typed values: by <see cref="ToJsString(object?)"/> in UTF-16
    /// code unit order; C# <c>null</c> entries are treated as JS <c>undefined</c> and moved to the end.
    /// </summary>
    public static void DefaultSort<T>(IList<T> list) => ArraySort(list, null, v => v is null);

    /// <summary>V8 SortCompareDefault on already-stringified values.</summary>
    private static double DefaultCompare(string x, string y)
    {
        int c = string.CompareOrdinal(x, y);
        return c < 0 ? -1 : c > 0 ? 1 : 0;
    }

    /// <summary>Port of V8's ArrayTimSort (array-sort.tq) over a work array.</summary>
    private sealed class TimSort<T>
    {
        private const int kMinGallopWins = 7;

        private readonly T[] workArray;
        private readonly Func<T, T, double> comparefn;
        private int minGallop = kMinGallopWins;
        private readonly List<int> runBase = [];
        private readonly List<int> runLength = [];
        private T[] tempArray = [];

        public TimSort(T[] workArray, Func<T, T, double> comparefn)
        {
            this.workArray = workArray;
            this.comparefn = comparefn;
        }

        /// <summary>V8 sortState.Compare: calls the comparator; a NaN result is 0.</summary>
        private double Compare(T x, T y)
        {
            double v = comparefn(x, y);
            return double.IsNaN(v) ? 0 : v;
        }

        private T[] GetTempArray(int requestedSize)
        {
            int minSize = System.Math.Max(requestedSize, 1);
            if (tempArray.Length < minSize) tempArray = new T[minSize];
            return tempArray;
        }

        public void Sort()
        {
            int length = workArray.Length;
            int remaining = length;
            // March over the array once, left to right, finding natural runs,
            // and extending short natural runs to minrun elements.
            int low = 0;
            int minRunLength = ComputeMinRunLength(remaining);
            while (remaining != 0)
            {
                int currentRunLength = CountAndMakeRun(low, low + remaining);
                // If the run is short, extend it to min(minRunLength, remaining).
                if (currentRunLength < minRunLength)
                {
                    int forcedRunLength = System.Math.Min(minRunLength, remaining);
                    BinaryInsertionSort(low, low + currentRunLength, low + forcedRunLength);
                    currentRunLength = forcedRunLength;
                }
                // Push run onto pending-runs stack, and maybe merge.
                runBase.Add(low);
                runLength.Add(currentRunLength);
                MergeCollapse();
                // Advance to find next run.
                low += currentRunLength;
                remaining -= currentRunLength;
            }
            MergeForceCollapse();
        }

        private static int ComputeMinRunLength(int nArg)
        {
            int n = nArg;
            int r = 0; // Becomes 1 if any 1 bits are shifted off.
            while (n >= 64)
            {
                r |= n & 1;
                n >>= 1;
            }
            return n + r;
        }

        /// <summary>Returns the length of the run beginning at low; a strictly descending run is reversed in place.</summary>
        private int CountAndMakeRun(int lowArg, int high)
        {
            int low = lowArg + 1;
            if (low == high) return 1;
            int runLen = 2;
            T elementLow = workArray[low];
            T elementLowPre = workArray[low - 1];
            double order = Compare(elementLow, elementLowPre);
            bool isDescending = order < 0;
            T previousElement = elementLow;
            for (int idx = low + 1; idx < high; ++idx)
            {
                T currentElement = workArray[idx];
                order = Compare(currentElement, previousElement);
                if (isDescending)
                {
                    if (order >= 0) break;
                }
                else
                {
                    if (order < 0) break;
                }
                previousElement = currentElement;
                ++runLen;
            }
            if (isDescending) System.Array.Reverse(workArray, lowArg, runLen);
            return runLen;
        }

        /// <summary>Sorts [low, high) by binary insertion, given that [low, startArg) is already sorted.</summary>
        private void BinaryInsertionSort(int low, int startArg, int high)
        {
            int start = low == startArg ? startArg + 1 : startArg;
            for (; start < high; ++start)
            {
                // Set left to where a[start] belongs.
                int left = low;
                int right = start;
                T pivot = workArray[start];
                // Invariants: pivot >= all in [low, left); pivot < all in [right, start).
                while (left < right)
                {
                    int mid = left + ((right - left) >> 1);
                    double order = Compare(pivot, workArray[mid]);
                    if (order < 0) right = mid;
                    else left = mid + 1;
                }
                // Slide over to make room.
                for (int p = start; p > left; --p) workArray[p] = workArray[p - 1];
                workArray[left] = pivot;
            }
        }

        /// <summary>Returns true iff run_length(n - 2) &gt; run_length(n - 1) + run_length(n).</summary>
        private bool RunInvariantEstablished(int n)
        {
            if (n < 2) return true;
            return runLength[n - 2] > runLength[n - 1] + runLength[n];
        }

        private void MergeCollapse()
        {
            while (runLength.Count > 1)
            {
                int n = runLength.Count - 2;
                if (!RunInvariantEstablished(n + 1) || !RunInvariantEstablished(n))
                {
                    if (runLength[n - 1] < runLength[n + 1]) --n;
                    MergeAt(n);
                }
                else if (runLength[n] <= runLength[n + 1])
                {
                    MergeAt(n);
                }
                else
                {
                    break;
                }
            }
        }

        private void MergeForceCollapse()
        {
            while (runLength.Count > 1)
            {
                int n = runLength.Count - 2;
                if (n > 0 && runLength[n - 1] < runLength[n + 1]) --n;
                MergeAt(n);
            }
        }

        /// <summary>Merges the two runs at stack indices i and i + 1.</summary>
        private void MergeAt(int i)
        {
            int stackSize = runLength.Count;
            int baseA = runBase[i];
            int lengthA = runLength[i];
            int baseB = runBase[i + 1];
            int lengthB = runLength[i + 1];
            // Record the length of the combined runs; if i is the 3rd-last run now, also slide over the last run
            // (which isn't involved in this merge). The current run i + 1 goes away in any case.
            runLength[i] = lengthA + lengthB;
            if (i == stackSize - 3)
            {
                runBase[i + 1] = runBase[i + 2];
                runLength[i + 1] = runLength[i + 2];
            }
            runBase.RemoveAt(stackSize - 1);
            runLength.RemoveAt(stackSize - 1);

            // Where does b start in a? Elements in a before that can be ignored, because they are already in place.
            T keyRight = workArray[baseB];
            int k = GallopRight(workArray, keyRight, baseA, lengthA, 0);
            baseA += k;
            lengthA -= k;
            if (lengthA == 0) return;

            // Where does a end in b? Elements in b after that can be ignored, because they are already in place.
            T keyLeft = workArray[baseA + lengthA - 1];
            lengthB = GallopLeft(workArray, keyLeft, baseB, lengthB, lengthB - 1);
            if (lengthB == 0) return;

            // Merge what remains of the runs, using a temp array with min(lengthA, lengthB) elements.
            if (lengthA <= lengthB) MergeLow(baseA, lengthA, baseB, lengthB);
            else MergeHigh(baseA, lengthA, baseB, lengthB);
        }

        /// <summary>
        /// Locates the proper position of key in a sorted array; if the array contains an element equal to key,
        /// returns the position immediately to the left of the leftmost equal element.
        /// </summary>
        private int GallopLeft(T[] array, T key, int @base, int length, int hint)
        {
            int lastOfs = 0;
            int offset = 1;
            T baseHintElement = array[@base + hint];
            double order = Compare(baseHintElement, key);
            if (order < 0)
            {
                // a[hint] < key: gallop right, until a[hint + lastOfs] < key <= a[hint + offset].
                int maxOfs = length - hint;
                while (offset < maxOfs)
                {
                    T offsetElement = array[@base + hint + offset];
                    order = Compare(offsetElement, key);
                    // a[hint + offset] >= key? Break.
                    if (order >= 0) break;
                    lastOfs = offset;
                    offset = (offset << 1) + 1; // 0, 1, 3, 7, 15, ...
                    // Integer overflow.
                    if (offset <= 0) offset = maxOfs;
                }
                if (offset > maxOfs) offset = maxOfs;
                // Translate back to positive offsets relative to base.
                lastOfs += hint;
                offset += hint;
            }
            else
            {
                // key <= a[hint]: gallop left, until a[hint - offset] < key <= a[hint - lastOfs].
                int maxOfs = hint + 1;
                while (offset < maxOfs)
                {
                    T offsetElement = array[@base + hint - offset];
                    order = Compare(offsetElement, key);
                    if (order < 0) break;
                    lastOfs = offset;
                    offset = (offset << 1) + 1; // 0, 1, 3, 7, 15, ...
                    // Integer overflow.
                    if (offset <= 0) offset = maxOfs;
                }
                if (offset > maxOfs) offset = maxOfs;
                // Translate back to positive offsets relative to base.
                int tmp = lastOfs;
                lastOfs = hint - offset;
                offset = hint - tmp;
            }
            // Now a[lastOfs] < key <= a[offset], so key belongs somewhere to the right of lastOfs but no farther
            // right than offset. Do a binary search, with invariant a[lastOfs - 1] < key <= a[offset].
            lastOfs++;
            while (lastOfs < offset)
            {
                int m = lastOfs + ((offset - lastOfs) >> 1);
                order = Compare(array[@base + m], key);
                if (order < 0) lastOfs = m + 1; // a[m] < key.
                else offset = m; // key <= a[m].
            }
            return offset;
        }

        /// <summary>
        /// Like GallopLeft, except that if the range contains an element equal to key, returns the position
        /// immediately to the right of the rightmost equal element.
        /// </summary>
        private int GallopRight(T[] array, T key, int @base, int length, int hint)
        {
            int lastOfs = 0;
            int offset = 1;
            T baseHintElement = array[@base + hint];
            double order = Compare(key, baseHintElement);
            if (order < 0)
            {
                // key < a[hint]: gallop left, until a[hint - offset] <= key < a[hint - lastOfs].
                int maxOfs = hint + 1;
                while (offset < maxOfs)
                {
                    T offsetElement = array[@base + hint - offset];
                    order = Compare(key, offsetElement);
                    if (order >= 0) break;
                    lastOfs = offset;
                    offset = (offset << 1) + 1; // 0, 1, 3, 7, 15, ...
                    // Integer overflow.
                    if (offset <= 0) offset = maxOfs;
                }
                if (offset > maxOfs) offset = maxOfs;
                // Translate back to positive offsets relative to base.
                int tmp = lastOfs;
                lastOfs = hint - offset;
                offset = hint - tmp;
            }
            else
            {
                // a[hint] <= key: gallop right, until a[hint + lastOfs] <= key < a[hint + offset].
                int maxOfs = length - hint;
                while (offset < maxOfs)
                {
                    T offsetElement = array[@base + hint + offset];
                    order = Compare(key, offsetElement);
                    // a[hint + ofs] <= key.
                    if (order < 0) break;
                    lastOfs = offset;
                    offset = (offset << 1) + 1; // 0, 1, 3, 7, 15, ...
                    // Integer overflow.
                    if (offset <= 0) offset = maxOfs;
                }
                if (offset > maxOfs) offset = maxOfs;
                // Translate back to positive offests relative to base.
                lastOfs += hint;
                offset += hint;
            }
            // Now a[lastOfs] <= key < a[offset], so key belongs somewhere to the right of lastOfs but no farther
            // right than offset. Do a binary search, with invariant a[lastOfs - 1] <= key < a[offset].
            lastOfs++;
            while (lastOfs < offset)
            {
                int m = lastOfs + ((offset - lastOfs) >> 1);
                order = Compare(key, array[@base + m]);
                if (order < 0) offset = m; // key < a[m].
                else lastOfs = m + 1; // a[m] <= key.
            }
            return offset;
        }

        /// <summary>Merges the lengthA elements starting at baseA with the lengthB elements starting at baseB in a stable way (lengthA &lt;= lengthB).</summary>
        private void MergeLow(int baseA, int lengthAArg, int baseB, int lengthBArg)
        {
            int lengthA = lengthAArg;
            int lengthB = lengthBArg;
            T[] temp = GetTempArray(lengthA);
            System.Array.Copy(workArray, baseA, temp, 0, lengthA);

            int dest = baseA;
            int cursorTemp = 0;
            int cursorB = baseB;

            workArray[dest++] = workArray[cursorB++];

            bool copyB;
            if (--lengthB == 0)
            {
                copyB = false;
            }
            else if (lengthA == 1)
            {
                copyB = true;
            }
            else
            {
                copyB = MergeLowLoop(temp, ref lengthA, ref lengthB, ref dest, ref cursorTemp, ref cursorB);
            }

            if (!copyB)
            {
                // Succeed:
                if (lengthA > 0) System.Array.Copy(temp, cursorTemp, workArray, dest, lengthA);
            }
            else
            {
                // CopyB: the last element of run A belongs at the end of the merge.
                System.Array.Copy(workArray, cursorB, workArray, dest, lengthB);
                workArray[dest + lengthB] = temp[cursorTemp];
            }
        }

        /// <summary>Main loop of MergeLow; returns true for the CopyB exit, false for Succeed.</summary>
        private bool MergeLowLoop(T[] temp, ref int lengthA, ref int lengthB, ref int dest, ref int cursorTemp, ref int cursorB)
        {
            int mg = minGallop;
            while (true)
            {
                int nofWinsA = 0; // # of times A won in a row.
                int nofWinsB = 0; // # of times B won in a row.

                // Do the straightforward thing until (if ever) one run appears to win consistently.
                while (true)
                {
                    double order = Compare(workArray[cursorB], temp[cursorTemp]);
                    if (order < 0)
                    {
                        workArray[dest++] = workArray[cursorB++];
                        ++nofWinsB;
                        --lengthB;
                        nofWinsA = 0;
                        if (lengthB == 0) return false;
                        if (nofWinsB >= mg) break;
                    }
                    else
                    {
                        workArray[dest++] = temp[cursorTemp++];
                        ++nofWinsA;
                        --lengthA;
                        nofWinsB = 0;
                        if (lengthA == 1) return true;
                        if (nofWinsA >= mg) break;
                    }
                }

                // One run is winning so consistently that galloping may be a huge win. So try that, and continue
                // galloping until (if ever) neither run appears to be winning consistently anymore.
                ++mg;
                bool firstIteration = true;
                while (nofWinsA >= kMinGallopWins || nofWinsB >= kMinGallopWins || firstIteration)
                {
                    firstIteration = false;
                    mg = System.Math.Max(1, mg - 1);
                    minGallop = mg;

                    nofWinsA = GallopRight(temp, workArray[cursorB], cursorTemp, lengthA, 0);
                    if (nofWinsA > 0)
                    {
                        System.Array.Copy(temp, cursorTemp, workArray, dest, nofWinsA);
                        dest += nofWinsA;
                        cursorTemp += nofWinsA;
                        lengthA -= nofWinsA;
                        if (lengthA == 1) return true;
                        // lengthA == 0 is impossible now if the comparison function is consistent, but we can't
                        // assume that it is.
                        if (lengthA == 0) return false;
                    }
                    workArray[dest++] = workArray[cursorB++];
                    if (--lengthB == 0) return false;

                    nofWinsB = GallopLeft(workArray, temp[cursorTemp], cursorB, lengthB, 0);
                    if (nofWinsB > 0)
                    {
                        System.Array.Copy(workArray, cursorB, workArray, dest, nofWinsB);
                        dest += nofWinsB;
                        cursorB += nofWinsB;
                        lengthB -= nofWinsB;
                        if (lengthB == 0) return false;
                    }
                    workArray[dest++] = temp[cursorTemp++];
                    if (--lengthA == 1) return true;
                }
                ++mg; // Penalize it for leaving galloping mode
                minGallop = mg;
            }
        }

        /// <summary>Merges the lengthA elements starting at baseA with the lengthB elements starting at baseB in a stable way (lengthA &gt; lengthB), backwards.</summary>
        private void MergeHigh(int baseA, int lengthAArg, int baseB, int lengthBArg)
        {
            int lengthA = lengthAArg;
            int lengthB = lengthBArg;
            T[] temp = GetTempArray(lengthB);
            System.Array.Copy(workArray, baseB, temp, 0, lengthB);

            // MergeHigh merges the two runs backwards.
            int dest = baseB + lengthB - 1;
            int cursorTemp = lengthB - 1;
            int cursorA = baseA + lengthA - 1;

            workArray[dest--] = workArray[cursorA--];

            bool copyA;
            if (--lengthA == 0)
            {
                copyA = false;
            }
            else if (lengthB == 1)
            {
                copyA = true;
            }
            else
            {
                copyA = MergeHighLoop(temp, baseA, ref lengthA, ref lengthB, ref dest, ref cursorTemp, ref cursorA);
            }

            if (!copyA)
            {
                // Succeed:
                if (lengthB > 0) System.Array.Copy(temp, 0, workArray, dest - (lengthB - 1), lengthB);
            }
            else
            {
                // CopyA: the first element of run B belongs at the front of the merge.
                dest -= lengthA;
                cursorA -= lengthA;
                System.Array.Copy(workArray, cursorA + 1, workArray, dest + 1, lengthA);
                workArray[dest] = temp[cursorTemp];
            }
        }

        /// <summary>Main loop of MergeHigh; returns true for the CopyA exit, false for Succeed.</summary>
        private bool MergeHighLoop(T[] temp, int baseA, ref int lengthA, ref int lengthB, ref int dest, ref int cursorTemp, ref int cursorA)
        {
            int mg = minGallop;
            while (true)
            {
                int nofWinsA = 0; // # of times A won in a row.
                int nofWinsB = 0; // # of times B won in a row.

                // Do the straightforward thing until (if ever) one run appears to win consistently.
                while (true)
                {
                    double order = Compare(temp[cursorTemp], workArray[cursorA]);
                    if (order < 0)
                    {
                        workArray[dest--] = workArray[cursorA--];
                        ++nofWinsA;
                        --lengthA;
                        nofWinsB = 0;
                        if (lengthA == 0) return false;
                        if (nofWinsA >= mg) break;
                    }
                    else
                    {
                        workArray[dest--] = temp[cursorTemp--];
                        ++nofWinsB;
                        --lengthB;
                        nofWinsA = 0;
                        if (lengthB == 1) return true;
                        if (nofWinsB >= mg) break;
                    }
                }

                // One run is winning so consistently that galloping may be a huge win. So try that, and continue
                // galloping until (if ever) neither run appears to be winning consistently anymore.
                ++mg;
                bool firstIteration = true;
                while (nofWinsA >= kMinGallopWins || nofWinsB >= kMinGallopWins || firstIteration)
                {
                    firstIteration = false;
                    mg = System.Math.Max(1, mg - 1);
                    minGallop = mg;

                    int k = GallopRight(workArray, temp[cursorTemp], baseA, lengthA, lengthA - 1);
                    nofWinsA = lengthA - k;
                    if (nofWinsA > 0)
                    {
                        dest -= nofWinsA;
                        cursorA -= nofWinsA;
                        System.Array.Copy(workArray, cursorA + 1, workArray, dest + 1, nofWinsA);
                        lengthA -= nofWinsA;
                        if (lengthA == 0) return false;
                    }
                    workArray[dest--] = temp[cursorTemp--];
                    if (--lengthB == 1) return true;

                    k = GallopLeft(temp, workArray[cursorA], 0, lengthB, lengthB - 1);
                    nofWinsB = lengthB - k;
                    if (nofWinsB > 0)
                    {
                        dest -= nofWinsB;
                        cursorTemp -= nofWinsB;
                        System.Array.Copy(temp, cursorTemp + 1, workArray, dest + 1, nofWinsB);
                        lengthB -= nofWinsB;
                        if (lengthB == 1) return true;
                        // lengthB == 0 is impossible now if the comparison function is consistent, but we can't
                        // assume that it is.
                        if (lengthB == 0) return false;
                    }
                    workArray[dest--] = workArray[cursorA--];
                    if (--lengthA == 0) return false;
                }
                ++mg; // Penalize it for leaving galloping mode
                minGallop = mg;
            }
        }
    }
}
