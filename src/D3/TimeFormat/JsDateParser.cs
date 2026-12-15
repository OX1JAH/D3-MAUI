// Not a port of a d3 file: JS `new Date(string)` / `Date.parse(string)` as implemented by V8 (src/date/dateparser.h,
// dateparser-inl.h, dateparser.cc and builtins-date.cc ParseDateTimeString), which d3-time-format's isoParse relies on
// (`isoParse` is `string => new Date(string)` in every engine that parses "2000-01-01T00:00:00.000Z").
// The structure follows V8's: an InputReader, a DateStringTokenizer, and the Day/Time/TimeZone composers; first the
// ES5 (ECMAScript Date Time String Format) parser, then V8's legacy (Safari-compatible) fallback parser on whatever is
// left. Verified against node 24 (V8 13.x) on the tables in tests/D3.Tests/TimeFormat/data/isoparse.json.
namespace D3Net;

internal static class JsDateParser
{
    private const int KNone = int.MaxValue; // V8 kNone = kMaxInt
    private const int KMaxSignificantDigits = 9;

    // V8 DateCache::kMaxTimeInMs and kMaxTimeBeforeUTCInMs.
    private const double KMaxTimeInMs = 864e13;
    private const double KMaxTimeBeforeUtcInMs = KMaxTimeInMs + 864e6;

    // V8 Smi::kMaxValue (31-bit Smis, as in node's 64-bit builds with pointer compression off: 2^31 - 1).
    private const long SmiMaxValue = int.MaxValue;
    private const long SmiMinValue = int.MinValue;

    /// <summary>
    /// JS <c>Date.parse(str)</c> (and <c>+new Date(str)</c>): the time value, or NaN when V8 rejects the string.
    /// Local times are resolved in <see cref="JsDate.LocalTimeZone"/>.
    /// </summary>
    internal static double Parse(string str)
    {
        var output = new double[OutputSize];
        if (!ParseFields(str, output)) return double.NaN;
        double day = JsDate.MakeDay(output[Year], output[Month], output[DayIndex]);
        double time = JsDate.MakeTime(output[Hour], output[Minute], output[Second], output[Millisecond]);
        double date = JsDate.MakeDate(day, time);
        if (double.IsNaN(output[UtcOffset]))
        {
            if (date >= -KMaxTimeBeforeUtcInMs && date <= KMaxTimeBeforeUtcInMs)
                date = JsDate.Utc(date);
            else
                return double.NaN;
        }
        else
        {
            date -= output[UtcOffset] * 1000.0;
            if (date < -KMaxTimeInMs || date > KMaxTimeInMs) return double.NaN;
        }
        return JsDate.TimeClip(date);
    }

    // Output slots (V8 DateParser::{YEAR, MONTH, DAY, HOUR, MINUTE, SECOND, MILLISECOND, UTC_OFFSET, OUTPUT_SIZE}).
    private const int Year = 0, Month = 1, DayIndex = 2, Hour = 3, Minute = 4, Second = 5, Millisecond = 6, UtcOffset = 7, OutputSize = 8;

    private static bool Between(int x, int lo, int hi) => (uint)(x - lo) <= (uint)(hi - lo);

    // ---- DateParser::Parse ------------------------------------------------------------------------------------------

    private static bool ParseFields(string str, double[] output)
    {
        var input = new InputReader(str);
        var scanner = new DateStringTokenizer(input);
        var tz = new TimeZoneComposer();
        var time = new TimeComposer();
        var day = new DayComposer();

        // Specification:
        // Accept ES5 ISO 8601 date-time-strings or legacy dates compatible with Safari.
        DateToken nextUnhandledToken = ParseES5DateTime(scanner, day, time, tz);
        if (nextUnhandledToken.IsInvalid) return false;
        bool hasReadNumber = !day.IsEmpty;
        // If there's anything left, continue with the legacy parser.
        for (DateToken token = nextUnhandledToken; !token.IsEndOfInput; token = scanner.Next())
        {
            if (token.IsNumber)
            {
                hasReadNumber = true;
                int n = token.Number;
                if (scanner.SkipSymbol(':'))
                {
                    if (scanner.SkipSymbol(':'))
                    {
                        // n + "::"
                        if (!time.IsEmpty) return false;
                        time.Add(n);
                        time.Add(0);
                    }
                    else
                    {
                        // n + ":"
                        if (!time.Add(n)) return false;
                        if (scanner.Peek().IsSymbol('.')) scanner.Next();
                    }
                }
                else if (scanner.SkipSymbol('.') && time.IsExpecting(n))
                {
                    time.Add(n);
                    if (!scanner.Peek().IsNumber) return false;
                    int ms = ReadMilliseconds(scanner.Next());
                    if (ms < 0) return false;
                    time.AddFinal(ms);
                }
                else if (tz.IsExpecting(n))
                {
                    tz.SetAbsoluteMinute(n);
                }
                else if (time.IsExpecting(n))
                {
                    time.AddFinal(n);
                    // Require end, white space, "Z", "+" or "-" immediately after finalizing time.
                    DateToken peek = scanner.Peek();
                    if (!peek.IsEndOfInput && !peek.IsWhiteSpace && !peek.IsKeywordZ && !peek.IsAsciiSign) return false;
                }
                else
                {
                    if (!day.Add(n)) return false;
                    scanner.SkipSymbol('-');
                }
            }
            else if (token.IsKeyword)
            {
                if (token.KeywordType == KeywordType.AmPm && !time.IsEmpty)
                {
                    time.SetHourOffset(token.KeywordValue);
                }
                else if (token.KeywordType == KeywordType.MonthName)
                {
                    day.SetNamedMonth(token.KeywordValue);
                    scanner.SkipSymbol('-');
                }
                else if (token.KeywordType == KeywordType.TimeZoneName && hasReadNumber)
                {
                    tz.Set(token.KeywordValue);
                }
                else
                {
                    // Garbage words are illegal if a number has been read.
                    if (hasReadNumber) return false;
                    // The first number has to be separated from garbage words by whitespace or other separators.
                    if (scanner.Peek().IsNumber) return false;
                }
            }
            else if (token.IsAsciiSign && (tz.IsUtc || !time.IsEmpty))
            {
                // Parse UTC offset (only after UTC or time).
                tz.SetSign(token.AsciiSign);
                // The following number may be empty.
                int n = 0;
                int length = 0;
                if (scanner.Peek().IsNumber)
                {
                    DateToken numberToken = scanner.Next();
                    length = numberToken.Length;
                    n = numberToken.Number;
                }
                hasReadNumber = true;

                if (scanner.Peek().IsSymbol(':'))
                {
                    tz.SetAbsoluteHour(n);
                    tz.SetAbsoluteMinute(KNone);
                }
                else if (length == 2 || length == 1)
                {
                    // Handle time zones like GMT-8
                    tz.SetAbsoluteHour(n);
                    tz.SetAbsoluteMinute(0);
                }
                else if (length == 4 || length == 3)
                {
                    // Handle time zones like GMT-0800
                    tz.SetAbsoluteHour(n / 100);
                    tz.SetAbsoluteMinute(n % 100);
                }
                else
                {
                    // No need to accept time zones like GMT-12345
                    return false;
                }
            }
            else if ((token.IsAsciiSign || token.IsSymbol(')')) && hasReadNumber)
            {
                // Extra sign or ')' is illegal if a number has been read.
                return false;
            }
            else
            {
                // Ignore other characters and whitespace.
            }
        }

        return day.Write(output) && time.Write(output) && tz.Write(output);
    }

    // ---- DateParser::ParseES5DateTime -------------------------------------------------------------------------------

    private static DateToken ParseES5DateTime(DateStringTokenizer scanner, DayComposer day, TimeComposer time, TimeZoneComposer tz)
    {
        // Parse mandatory date: [('-'|'+')yy]yyyy[':'MM[':'DD]]
        if (scanner.Peek().IsAsciiSign)
        {
            // Keep the sign token, so invalid dates can be detected
            DateToken signToken = scanner.Next();
            if (!scanner.Peek().IsFixedLengthNumber(6)) return signToken;
            int sign = signToken.AsciiSign;
            int year = scanner.Next().Number;
            if (sign < 0 && year == 0) return signToken;
            day.Add(sign * year);
        }
        else if (scanner.Peek().IsFixedLengthNumber(4))
        {
            day.Add(scanner.Next().Number);
        }
        else
        {
            return scanner.Next();
        }
        if (scanner.SkipSymbol('-'))
        {
            if (!scanner.Peek().IsFixedLengthNumber(2) || !DayComposer.IsMonth(scanner.Peek().Number)) return scanner.Next();
            day.Add(scanner.Next().Number);
            if (scanner.SkipSymbol('-'))
            {
                if (!scanner.Peek().IsFixedLengthNumber(2) || !DayComposer.IsDay(scanner.Peek().Number)) return scanner.Next();
                day.Add(scanner.Next().Number);
            }
        }
        // Check for optional time: 'T'HH':'mm[':'ss['.'sss]]Z
        if (!scanner.Peek().IsKeywordType(KeywordType.TimeSeparator))
        {
            if (!scanner.Peek().IsEndOfInput) return scanner.Next();
        }
        else
        {
            // ES5 Date Time String time part is present.
            scanner.Next();
            if (!scanner.Peek().IsFixedLengthNumber(2) || !Between(scanner.Peek().Number, 0, 24)) return DateToken.Invalid();
            // Allow 24:00[:00[.000]], but no other time starting with 24.
            bool hourIs24 = scanner.Peek().Number == 24;
            time.Add(scanner.Next().Number);
            if (!scanner.SkipSymbol(':')) return DateToken.Invalid();
            if (!scanner.Peek().IsFixedLengthNumber(2) || !TimeComposer.IsMinute(scanner.Peek().Number)
                || (hourIs24 && scanner.Peek().Number > 0))
                return DateToken.Invalid();
            time.Add(scanner.Next().Number);
            if (scanner.SkipSymbol(':'))
            {
                if (!scanner.Peek().IsFixedLengthNumber(2) || !TimeComposer.IsSecond(scanner.Peek().Number)
                    || (hourIs24 && scanner.Peek().Number > 0))
                    return DateToken.Invalid();
                time.Add(scanner.Next().Number);
                if (scanner.SkipSymbol('.'))
                {
                    if (!scanner.Peek().IsNumber || (hourIs24 && scanner.Peek().Number > 0)) return DateToken.Invalid();
                    // Allow more or less than the mandated three digits.
                    time.Add(ReadMilliseconds(scanner.Next()));
                }
            }
            // Check for optional timezone designation: 'Z' | ('+'|'-')hh':'mm
            if (scanner.Peek().IsKeywordZ)
            {
                scanner.Next();
                tz.Set(0);
            }
            else if (scanner.Peek().IsSymbol('+') || scanner.Peek().IsSymbol('-'))
            {
                tz.SetSign(scanner.Next().Symbol == '+' ? 1 : -1);
                if (scanner.Peek().IsFixedLengthNumber(4))
                {
                    // hhmm extension syntax.
                    int hourmin = scanner.Next().Number;
                    int hour = hourmin / 100;
                    int min = hourmin % 100;
                    if (!TimeComposer.IsHour(hour) || !TimeComposer.IsMinute(min)) return DateToken.Invalid();
                    tz.SetAbsoluteHour(hour);
                    tz.SetAbsoluteMinute(min);
                }
                else
                {
                    if (!scanner.Peek().IsFixedLengthNumber(2) || !TimeComposer.IsHour(scanner.Peek().Number)) return DateToken.Invalid();
                    tz.SetAbsoluteHour(scanner.Next().Number);
                    if (!scanner.SkipSymbol(':')) return DateToken.Invalid();
                    if (!scanner.Peek().IsFixedLengthNumber(2) || !TimeComposer.IsMinute(scanner.Peek().Number)) return DateToken.Invalid();
                    tz.SetAbsoluteMinute(scanner.Next().Number);
                }
            }
            if (!scanner.Peek().IsEndOfInput) return DateToken.Invalid();
        }
        // Successfully parsed ES5 Date Time String.
        // ES#sec-date-time-string-format Date Time String Format
        // "When the time zone offset is absent, date-only forms are interpreted as a UTC time and date-time forms are
        //  interpreted as a local time."
        if (tz.IsEmpty && time.IsEmpty) tz.Set(0);
        day.SetIsoDate();
        return DateToken.EndOfInput();
    }

    // ---- DateParser::ReadMilliseconds ---------------------------------------------------------------------------------

    private static int ReadMilliseconds(DateToken token)
    {
        // Read first three significant digits of the original numeral, as inferred from the value and the number of
        // digits. I.e., use the number of digits to see if there were leading zeros.
        int number = token.Number;
        int length = token.Length;
        if (length < 3)
        {
            // Less than three digits. Multiply to put most significant digit in hundreds position.
            if (length == 1) number *= 100;
            else if (length == 2) number *= 10;
        }
        else if (length > 3)
        {
            if (length > KMaxSignificantDigits) length = KMaxSignificantDigits;
            // More than three digits. Divide by 10^(length - 3) to get three most significant digits.
            int factor = 1;
            do
            {
                factor *= 10;
                length--;
            } while (length > 3);
            number /= factor;
        }
        return number;
    }

    // ---- InputReader ------------------------------------------------------------------------------------------------

    private sealed class InputReader
    {
        private readonly string buffer;
        private int index;
        private int ch;

        public InputReader(string s)
        {
            buffer = s;
            Next();
        }

        public int Position => index;

        public void Next()
        {
            ch = index < buffer.Length ? buffer[index] : 0;
            index++;
        }

        // Read a string of digits as an unsigned number. Cap value at kMaxInt, but skip remaining digits if necessary.
        public int ReadUnsignedNumeral()
        {
            int n = 0;
            int i = 0;
            // First, skip leading zeros
            while (ch == '0') Next();
            // And then, do the conversion
            while (IsAsciiDigit)
            {
                if (i < KMaxSignificantDigits) n = n * 10 + ch - '0';
                i++;
                Next();
            }
            return n;
        }

        // Read a word (sequence of chars. >= 'A'), fill the given buffer with a lower-case prefix, and pad any
        // remainder of the buffer with zeroes. Return the number of chars read.
        public int ReadWord(int[] prefix, int prefixSize)
        {
            int len;
            for (len = 0; IsAsciiAlphaOrAbove && !IsWhiteSpaceChar; Next(), len++)
            {
                if (len < prefixSize) prefix[len] = ch | 0x20; // AsciiAlphaToLower
            }
            for (int i = len; i < prefixSize; i++) prefix[i] = 0;
            return len;
        }

        // The skip methods return whether they actually skipped something.
        public bool Skip(int c)
        {
            if (ch == c)
            {
                Next();
                return true;
            }
            return false;
        }

        public bool SkipWhiteSpace()
        {
            if (IsWhiteSpaceOrLineTerminator(ch))
            {
                Next();
                return true;
            }
            return false;
        }

        public bool SkipParentheses()
        {
            if (ch != '(') return false;
            int balance = 0;
            do
            {
                if (ch == ')') --balance;
                else if (ch == '(') ++balance;
                Next();
            } while (balance > 0 && ch != 0);
            return true;
        }

        // Character testing/classification. Non-ASCII digits are not supported.
        public bool IsEnd => ch == 0;
        public bool IsAsciiDigit => ch >= '0' && ch <= '9';
        public bool IsAsciiAlphaOrAbove => ch >= 'A';
        public bool IsWhiteSpaceChar => IsWhiteSpace(ch);
    }

    // V8 IsWhiteSpace: the ECMAScript WhiteSpace production (TAB, VT, FF, SP, NBSP, ZWNBSP and the Zs category).
    private static bool IsWhiteSpace(int c) => c switch
    {
        0x09 or 0x0B or 0x0C or 0x20 or 0xA0 or 0x1680 or 0x202F or 0x205F or 0x3000 or 0xFEFF => true,
        >= 0x2000 and <= 0x200A => true,
        _ => false,
    };

    // V8 IsWhiteSpaceOrLineTerminator: WhiteSpace plus LF, CR, LS and PS.
    private static bool IsWhiteSpaceOrLineTerminator(int c) =>
        IsWhiteSpace(c) || c == 0x0A || c == 0x0D || c == 0x2028 || c == 0x2029;

    // ---- DateToken / KeywordTable -----------------------------------------------------------------------------------

    private enum KeywordType
    {
        Invalid = 0,
        MonthName = 1,
        TimeZoneName = 2,
        TimeSeparator = 3,
        AmPm = 4,
    }

    private const int KInvalidTokenTag = -6, KUnknownTokenTag = -5, KWhiteSpaceTag = -4, KNumberTag = -3,
        KSymbolTag = -2, KEndOfInputTag = -1;

    private readonly struct DateToken(int tag, int length, int value)
    {
        private readonly int tag = tag;

        public int Length { get; } = length;
        private int Value { get; } = value;

        public bool IsInvalid => tag == KInvalidTokenTag;
        public bool IsUnknown => tag == KUnknownTokenTag;
        public bool IsNumber => tag == KNumberTag;
        public bool IsSymbol() => tag == KSymbolTag;
        public bool IsWhiteSpace => tag == KWhiteSpaceTag;
        public bool IsEndOfInput => tag == KEndOfInputTag;
        public bool IsKeyword => tag >= 0;

        public int Number => Value;
        public KeywordType KeywordType => (KeywordType)tag;
        public int KeywordValue => Value;
        public char Symbol => (char)Value;
        public bool IsSymbol(char symbol) => IsSymbol() && Value == symbol;
        public bool IsKeywordType(KeywordType t) => tag == (int)t;
        public bool IsFixedLengthNumber(int length) => IsNumber && Length == length;
        public bool IsAsciiSign => tag == KSymbolTag && (Value == '-' || Value == '+');
        public int AsciiSign => 44 - Value; // 1 for '+', -1 for '-'
        public bool IsKeywordZ => tag == (int)KeywordType.TimeZoneName && Length == 1 && Value == 0;

        public static DateToken NumberToken(int value, int length) => new(KNumberTag, length, value);
        public static DateToken SymbolToken(int symbol) => new(KSymbolTag, 1, symbol);
        public static DateToken WhiteSpace(int length) => new(KWhiteSpaceTag, length, -1);
        public static DateToken Unknown() => new(KUnknownTokenTag, 1, -1);
        public static DateToken Invalid() => new(KInvalidTokenTag, 0, -1);
        public static DateToken EndOfInput() => new(KEndOfInputTag, 0, -1);
        public static DateToken Keyword(KeywordType type, int value, int length) => new((int)type, length, value);
    }

    private static readonly (string Prefix, KeywordType Type, int Value)[] KeywordTable =
    [
        ("jan", KeywordType.MonthName, 1),
        ("feb", KeywordType.MonthName, 2),
        ("mar", KeywordType.MonthName, 3),
        ("apr", KeywordType.MonthName, 4),
        ("may", KeywordType.MonthName, 5),
        ("jun", KeywordType.MonthName, 6),
        ("jul", KeywordType.MonthName, 7),
        ("aug", KeywordType.MonthName, 8),
        ("sep", KeywordType.MonthName, 9),
        ("oct", KeywordType.MonthName, 10),
        ("nov", KeywordType.MonthName, 11),
        ("dec", KeywordType.MonthName, 12),
        ("am\0", KeywordType.AmPm, 0),
        ("pm\0", KeywordType.AmPm, 12),
        ("ut\0", KeywordType.TimeZoneName, 0),
        ("utc", KeywordType.TimeZoneName, 0),
        ("z\0\0", KeywordType.TimeZoneName, 0),
        ("gmt", KeywordType.TimeZoneName, 0),
        ("cdt", KeywordType.TimeZoneName, -5),
        ("cst", KeywordType.TimeZoneName, -6),
        ("edt", KeywordType.TimeZoneName, -4),
        ("est", KeywordType.TimeZoneName, -5),
        ("mdt", KeywordType.TimeZoneName, -6),
        ("mst", KeywordType.TimeZoneName, -7),
        ("pdt", KeywordType.TimeZoneName, -7),
        ("pst", KeywordType.TimeZoneName, -8),
        ("t\0\0", KeywordType.TimeSeparator, 0),
    ];

    private const int KPrefixLength = 3;

    // KeywordTable::Lookup: returns the index of the matching entry, or KeywordTable.Length (the INVALID entry).
    private static int LookupKeyword(int[] pre, int len)
    {
        int i;
        for (i = 0; i < KeywordTable.Length; i++)
        {
            var entry = KeywordTable[i];
            int j = 0;
            while (j < KPrefixLength && pre[j] == entry.Prefix[j]) j++;
            // Check if we have a match and the length is legal. Word longer than keyword is only allowed for month names.
            if (j == KPrefixLength && (len <= KPrefixLength || entry.Type == KeywordType.MonthName)) return i;
        }
        return i;
    }

    // ---- DateStringTokenizer ----------------------------------------------------------------------------------------

    private sealed class DateStringTokenizer
    {
        private readonly InputReader input;
        private DateToken next;

        public DateStringTokenizer(InputReader input)
        {
            this.input = input;
            next = Scan();
        }

        public DateToken Next()
        {
            DateToken result = next;
            next = Scan();
            return result;
        }

        public DateToken Peek() => next;

        public bool SkipSymbol(char symbol)
        {
            if (next.IsSymbol(symbol))
            {
                next = Scan();
                return true;
            }
            return false;
        }

        private DateToken Scan()
        {
            int prePos = input.Position;
            if (input.IsEnd) return DateToken.EndOfInput();
            if (input.IsAsciiDigit)
            {
                int n = input.ReadUnsignedNumeral();
                int length = input.Position - prePos;
                return DateToken.NumberToken(n, length);
            }
            if (input.Skip(':')) return DateToken.SymbolToken(':');
            if (input.Skip('-')) return DateToken.SymbolToken('-');
            if (input.Skip('+')) return DateToken.SymbolToken('+');
            if (input.Skip('.')) return DateToken.SymbolToken('.');
            if (input.Skip(')')) return DateToken.SymbolToken(')');
            if (input.IsAsciiAlphaOrAbove && !input.IsWhiteSpaceChar)
            {
                var buffer = new int[KPrefixLength];
                int length = input.ReadWord(buffer, KPrefixLength);
                int index = LookupKeyword(buffer, length);
                return index < KeywordTable.Length
                    ? DateToken.Keyword(KeywordTable[index].Type, KeywordTable[index].Value, length)
                    : DateToken.Keyword(KeywordType.Invalid, 0, length);
            }
            if (input.SkipWhiteSpace()) return DateToken.WhiteSpace(input.Position - prePos);
            if (input.SkipParentheses()) return DateToken.Unknown();
            input.Next();
            return DateToken.Unknown();
        }
    }

    // ---- TimeZoneComposer -------------------------------------------------------------------------------------------

    private sealed class TimeZoneComposer
    {
        private int sign = KNone, hour = KNone, minute = KNone;

        public void Set(int offsetInHours)
        {
            sign = offsetInHours < 0 ? -1 : 1;
            hour = offsetInHours * sign;
            minute = 0;
        }

        public void SetSign(int s) => sign = s < 0 ? -1 : 1;
        public void SetAbsoluteHour(int h) => hour = h;
        public void SetAbsoluteMinute(int m) => minute = m;
        public bool IsExpecting(int n) => hour != KNone && minute == KNone && TimeComposer.IsMinute(n);
        public bool IsUtc => hour == 0 && minute == 0;
        public bool IsEmpty => hour == KNone;

        public bool Write(double[] output)
        {
            if (sign != KNone)
            {
                if (hour == KNone) hour = 0;
                if (minute == KNone) minute = 0;
                // Avoid signed integer overflow (undefined behavior) by doing unsigned arithmetic.
                uint totalSecondsUnsigned = unchecked((uint)hour * 3600U + (uint)minute * 60U);
                if (totalSecondsUnsigned > SmiMaxValue) return false;
                int totalSeconds = (int)totalSecondsUnsigned;
                if (sign < 0) totalSeconds = -totalSeconds;
                output[UtcOffset] = totalSeconds;
            }
            else
            {
                output[UtcOffset] = double.NaN;
            }
            return true;
        }
    }

    // ---- TimeComposer -----------------------------------------------------------------------------------------------

    private sealed class TimeComposer
    {
        private const int KSize = 4;
        private readonly int[] comp = new int[KSize];
        private int index;
        private int hourOffset = KNone;

        public bool IsEmpty => index == 0;

        public bool IsExpecting(int n) =>
            (index == 1 && IsMinute(n)) || (index == 2 && IsSecond(n)) || (index == 3 && IsMillisecond(n));

        public bool Add(int n)
        {
            if (index < KSize)
            {
                comp[index++] = n;
                return true;
            }
            return false;
        }

        public bool AddFinal(int n)
        {
            if (!Add(n)) return false;
            while (index < KSize) comp[index++] = 0;
            return true;
        }

        public void SetHourOffset(int n) => hourOffset = n;

        public static bool IsMinute(int x) => Between(x, 0, 59);
        public static bool IsHour(int x) => Between(x, 0, 23);
        public static bool IsSecond(int x) => Between(x, 0, 59);
        private static bool IsHour12(int x) => Between(x, 0, 12);
        private static bool IsMillisecond(int x) => Between(x, 0, 999);

        public bool Write(double[] output)
        {
            // All time slots default to 0
            while (index < KSize) comp[index++] = 0;

            int hour = comp[0];
            int minute = comp[1];
            int second = comp[2];
            int millisecond = comp[3];

            if (hourOffset != KNone)
            {
                if (!IsHour12(hour)) return false;
                hour %= 12;
                hour += hourOffset;
            }

            if (!IsHour(hour) || !IsMinute(minute) || !IsSecond(second) || !IsMillisecond(millisecond))
            {
                // A 24th hour is allowed if minutes, seconds, and milliseconds are 0
                if (hour != 24 || minute != 0 || second != 0 || millisecond != 0) return false;
            }

            output[Hour] = hour;
            output[Minute] = minute;
            output[Second] = second;
            output[Millisecond] = millisecond;
            return true;
        }
    }

    // ---- DayComposer ------------------------------------------------------------------------------------------------

    private sealed class DayComposer
    {
        private const int KSize = 3;
        private readonly int[] comp = new int[KSize];
        private int index;
        private int namedMonth = KNone;
        // If set, ensures that data is always parsed in year-month-date order.
        private bool isIsoDate;

        public bool IsEmpty => index == 0;

        public bool Add(int n)
        {
            if (index < KSize)
            {
                comp[index] = n;
                index++;
                return true;
            }
            return false;
        }

        public void SetNamedMonth(int n) => namedMonth = n;
        public void SetIsoDate() => isIsoDate = true;
        public static bool IsMonth(int x) => Between(x, 1, 12);
        public static bool IsDay(int x) => Between(x, 1, 31);

        public bool Write(double[] output)
        {
            if (index < 1) return false;
            // Day and month defaults to 1.
            while (index < KSize) comp[index++] = 1;

            int year = 0; // Default year is 0 (=> 2000) for KJS compatibility.
            int month;
            int day;

            if (namedMonth == KNone)
            {
                if (isIsoDate || (index == 3 && !IsDay(comp[0])))
                {
                    // YMD
                    year = comp[0];
                    month = comp[1];
                    day = comp[2];
                }
                else
                {
                    // MD(Y)
                    month = comp[0];
                    day = comp[1];
                    if (index == 3) year = comp[2];
                }
            }
            else
            {
                month = namedMonth;
                if (index == 1)
                {
                    // MD or DM
                    day = comp[0];
                }
                else if (!IsDay(comp[0]))
                {
                    // YMD, MYD, or YDM
                    year = comp[0];
                    day = comp[1];
                }
                else
                {
                    // DMY, MDY, or DYM
                    day = comp[0];
                    year = comp[1];
                }
            }

            if (!isIsoDate)
            {
                if (Between(year, 0, 49)) year += 2000;
                else if (Between(year, 50, 99)) year += 1900;
            }

            if (!(year >= SmiMinValue && year <= SmiMaxValue) || !IsMonth(month) || !IsDay(day)) return false;

            output[Year] = year;
            output[Month] = month - 1; // 0-based
            output[DayIndex] = day;
            return true;
        }
    }
}
