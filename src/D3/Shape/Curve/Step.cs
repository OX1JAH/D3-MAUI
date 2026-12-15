// Port of d3-shape/src/curve/step.js
namespace D3Net;

// function Step(context, t)
internal sealed class StepCurve(IPathContext context, double t) : ICurve
{
    private readonly IPathContext _context = context;
    private double _t = t;
    private double _line = double.NaN; // JS: initially undefined
    private int _point;
    private double _x, _y;

    public void AreaStart() => _line = 0;

    public void AreaEnd() => _line = double.NaN;

    public void LineStart()
    {
        _x = _y = double.NaN;
        _point = 0;
    }

    public void LineEnd()
    {
        if (0 < _t && _t < 1 && _point == 2) _context.LineTo(_x, _y);
        if (CurveState.T(_line) || (_line != 0 && _point == 1)) _context.ClosePath();
        if (_line >= 0) { _t = 1 - _t; _line = 1 - _line; }
    }

    public void Point(double x, double y)
    {
        switch (_point)
        {
            case 0: _point = 1; if (CurveState.T(_line)) _context.LineTo(x, y); else _context.MoveTo(x, y); break;
            case 1: _point = 2; goto default; // falls through
            default:
            {
                if (_t <= 0)
                {
                    _context.LineTo(_x, y);
                    _context.LineTo(x, y);
                }
                else
                {
                    double x1 = _x * (1 - _t) + x * _t;
                    _context.LineTo(x1, _y);
                    _context.LineTo(x1, y);
                }
                break;
            }
        }
        _x = x; _y = y;
    }
}

/// <summary>Holders of the step curve factory instances.</summary>
internal static class ShapeCurveStep
{
    // export default function(context) { return new Step(context, 0.5); }
    internal static readonly CurveFactory Step = new(context => new StepCurve(context, 0.5));

    // export function stepBefore(context)
    internal static readonly CurveFactory Before = new(context => new StepCurve(context, 0));

    // export function stepAfter(context)
    internal static readonly CurveFactory After = new(context => new StepCurve(context, 1));
}

public static partial class D3
{
    /// <summary>Produces a piecewise constant function (a step function) consisting of alternating horizontal and vertical lines. The y-value changes at the midpoint of each pair of adjacent x-values.</summary>
    public static CurveFactory CurveStep => ShapeCurveStep.Step;

    /// <summary>Produces a piecewise constant function (a step function) consisting of alternating horizontal and vertical lines. The y-value changes after the x-value.</summary>
    public static CurveFactory CurveStepAfter => ShapeCurveStep.After;

    /// <summary>Produces a piecewise constant function (a step function) consisting of alternating horizontal and vertical lines. The y-value changes before the x-value.</summary>
    public static CurveFactory CurveStepBefore => ShapeCurveStep.Before;
}
