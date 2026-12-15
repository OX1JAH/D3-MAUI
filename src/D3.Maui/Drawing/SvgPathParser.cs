using System.Globalization;
using Microsoft.Maui.Graphics;

namespace D3Net.Maui;

/// <summary>
/// Parses SVG path data (the <c>d</c> attribute, SVG 1.1 §8.3 / SVG 2 path grammar) into a <see cref="PathF"/>:
/// every command (<c>M L H V C S Q T A Z</c>, absolute and relative), implicit command repetition (extra pairs after
/// <c>M</c> are line-tos), compact number forms (<c>1.5.5</c>, <c>1e-3</c>, <c>-1-2</c>) and the arc flag grammar
/// (flags may be written without separators: <c>a10 10 0 0110 10</c>). Elliptical arcs become cubic Béziers.
/// As browsers do, parsing stops at the first error and the path up to that point is kept.
/// </summary>
public static class SvgPathParser
{
    /// <summary>Parses <paramref name="d"/> into a new path (empty for null or invalid data).</summary>
    public static PathF Parse(string? d)
    {
        var path = new PathF();
        Append(path, d);
        return path;
    }

    /// <summary>Parses <paramref name="d"/> and appends its segments to <paramref name="path"/>.</summary>
    /// <returns>False when the data contained an error (the segments before it are kept).</returns>
    public static bool Append(PathF path, string? d)
    {
        ArgumentNullException.ThrowIfNull(path);
        if (string.IsNullOrWhiteSpace(d)) return true;
        var s = new Scanner(d);
        double cx = 0, cy = 0;       // current point
        double sx = 0, sy = 0;       // subpath start
        double qx = 0, qy = 0;       // last quadratic control point (for T)
        double c2x = 0, c2y = 0;     // last cubic second control point (for S)
        char prev = ' ';
        bool started = false, closed = false;
        s.SkipWsp();
        if (s.End) return true;
        char cmd = s.Peek();
        if (cmd is not ('M' or 'm')) return false;
        while (true)
        {
            s.SkipWsp();
            if (s.End) return true;
            char c = s.Peek();
            if (IsCommand(c))
            {
                cmd = c;
                s.Advance();
            }
            else if (prev == ' ' || prev is 'Z' or 'z' || !s.StartsNumber())
            {
                return false; // a number where no command can repeat
            }
            else
            {
                // Implicit repetition: after M/m the repeated command is L/l.
                cmd = prev switch { 'M' => 'L', 'm' => 'l', _ => prev };
            }
            bool rel = char.IsLower(cmd);
            char up = char.ToUpperInvariant(cmd);
            if (up != 'M' && !started) return false;
            if (closed && up is not ('M' or 'Z'))
            {
                // A segment after Z starts again at the subpath start.
                path.MoveTo((float)sx, (float)sy);
                closed = false;
            }
            switch (up)
            {
                case 'Z':
                    path.Close();
                    cx = sx;
                    cy = sy;
                    closed = true;
                    break;
                case 'M':
                {
                    if (!s.Number(out double x) || !s.Number(out double y)) return false;
                    if (rel) { x += cx; y += cy; }
                    path.MoveTo((float)x, (float)y);
                    cx = sx = x;
                    cy = sy = y;
                    started = true;
                    closed = false;
                    break;
                }
                case 'L':
                {
                    if (!s.Number(out double x) || !s.Number(out double y)) return false;
                    if (rel) { x += cx; y += cy; }
                    path.LineTo((float)x, (float)y);
                    cx = x;
                    cy = y;
                    break;
                }
                case 'H':
                {
                    if (!s.Number(out double x)) return false;
                    if (rel) x += cx;
                    path.LineTo((float)x, (float)cy);
                    cx = x;
                    break;
                }
                case 'V':
                {
                    if (!s.Number(out double y)) return false;
                    if (rel) y += cy;
                    path.LineTo((float)cx, (float)y);
                    cy = y;
                    break;
                }
                case 'C':
                {
                    if (!s.Number(out double x1) || !s.Number(out double y1) || !s.Number(out double x2) || !s.Number(out double y2)
                        || !s.Number(out double x) || !s.Number(out double y)) return false;
                    if (rel) { x1 += cx; y1 += cy; x2 += cx; y2 += cy; x += cx; y += cy; }
                    path.CurveTo((float)x1, (float)y1, (float)x2, (float)y2, (float)x, (float)y);
                    c2x = x2;
                    c2y = y2;
                    cx = x;
                    cy = y;
                    break;
                }
                case 'S':
                {
                    if (!s.Number(out double x2) || !s.Number(out double y2) || !s.Number(out double x) || !s.Number(out double y)) return false;
                    if (rel) { x2 += cx; y2 += cy; x += cx; y += cy; }
                    double x1 = cx, y1 = cy;
                    if (char.ToUpperInvariant(prev) is 'C' or 'S') { x1 = 2 * cx - c2x; y1 = 2 * cy - c2y; }
                    path.CurveTo((float)x1, (float)y1, (float)x2, (float)y2, (float)x, (float)y);
                    c2x = x2;
                    c2y = y2;
                    cx = x;
                    cy = y;
                    break;
                }
                case 'Q':
                {
                    if (!s.Number(out double x1) || !s.Number(out double y1) || !s.Number(out double x) || !s.Number(out double y)) return false;
                    if (rel) { x1 += cx; y1 += cy; x += cx; y += cy; }
                    path.QuadTo((float)x1, (float)y1, (float)x, (float)y);
                    qx = x1;
                    qy = y1;
                    cx = x;
                    cy = y;
                    break;
                }
                case 'T':
                {
                    if (!s.Number(out double x) || !s.Number(out double y)) return false;
                    if (rel) { x += cx; y += cy; }
                    double x1 = cx, y1 = cy;
                    if (char.ToUpperInvariant(prev) is 'Q' or 'T') { x1 = 2 * cx - qx; y1 = 2 * cy - qy; }
                    path.QuadTo((float)x1, (float)y1, (float)x, (float)y);
                    qx = x1;
                    qy = y1;
                    cx = x;
                    cy = y;
                    break;
                }
                case 'A':
                {
                    if (!s.Number(out double rx) || !s.Number(out double ry) || !s.Number(out double angle)
                        || !s.Flag(out bool large) || !s.Flag(out bool sweep) || !s.Number(out double x) || !s.Number(out double y)) return false;
                    if (rel) { x += cx; y += cy; }
                    ArcGeometry.AppendSvgArc(path, cx, cy, rx, ry, angle, large, sweep, x, y);
                    cx = x;
                    cy = y;
                    break;
                }
                default:
                    return false;
            }
            prev = cmd;
        }
    }

    private static bool IsCommand(char c) => c is 'M' or 'm' or 'Z' or 'z' or 'L' or 'l' or 'H' or 'h' or 'V' or 'v'
        or 'C' or 'c' or 'S' or 's' or 'Q' or 'q' or 'T' or 't' or 'A' or 'a';

    /// <summary>A forward-only tokenizer over path data.</summary>
    private ref struct Scanner(string text)
    {
        private readonly string _t = text;
        private int _i;

        public readonly bool End => _i >= _t.Length;

        public readonly char Peek() => _t[_i];

        public void Advance() => _i++;

        public void SkipWsp()
        {
            while (_i < _t.Length && IsWsp(_t[_i])) _i++;
        }

        private void SkipCommaWsp()
        {
            SkipWsp();
            if (_i < _t.Length && _t[_i] == ',') { _i++; SkipWsp(); }
        }

        public readonly bool StartsNumber()
        {
            if (_i >= _t.Length) return false;
            char c = _t[_i];
            return c is '+' or '-' or '.' || char.IsAsciiDigit(c);
        }

        public bool Number(out double value)
        {
            value = 0;
            SkipCommaWsp();
            int start = _i;
            if (_i < _t.Length && _t[_i] is '+' or '-') _i++;
            int digits = 0;
            while (_i < _t.Length && char.IsAsciiDigit(_t[_i])) { _i++; digits++; }
            if (_i < _t.Length && _t[_i] == '.')
            {
                _i++;
                while (_i < _t.Length && char.IsAsciiDigit(_t[_i])) { _i++; digits++; }
            }
            if (digits == 0) { _i = start; return false; }
            if (_i < _t.Length && _t[_i] is 'e' or 'E')
            {
                int save = _i;
                _i++;
                if (_i < _t.Length && _t[_i] is '+' or '-') _i++;
                int exp = 0;
                while (_i < _t.Length && char.IsAsciiDigit(_t[_i])) { _i++; exp++; }
                if (exp == 0) _i = save;
            }
            return double.TryParse(_t.AsSpan(start, _i - start), NumberStyles.Float, CultureInfo.InvariantCulture, out value);
        }

        public bool Flag(out bool value)
        {
            value = false;
            SkipCommaWsp();
            if (_i >= _t.Length || _t[_i] is not ('0' or '1')) return false;
            value = _t[_i] == '1';
            _i++;
            return true;
        }

        private static bool IsWsp(char c) => c is ' ' or '\t' or '\n' or '\r' or '\f';
    }
}
