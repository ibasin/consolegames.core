using LvivPK01GameEngine;

namespace DotDemo;

public class Firefly : BigInsect
{
    #region Constructors
    public Firefly(Point location) : base(location)
    {
        Body = new ConsoleSprite();

        var color = ConsoleColor.Yellow;

        Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(1, 0), 'V', color));

        Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(0, 1), '=', color));
        Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(1, 1), '0', color));
        Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(2, 1), '=', color));

        Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(1, 2), 'U', ConsoleColor.Red));
    }
    #endregion

    #region Properties
    public sealed override ConsoleSprite Body { get; }
    #endregion
}