using LvivPK01GameEngine;

namespace DotDemo
{
    public class Spider : BigInsect
    {
        #region Constructors
        public Spider(Point location) : base(location)
        {
            Body = new Sprite();

            var color = ConsoleColor.Cyan;

            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(0, 0), '\\', color));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(2, 0), '/', color));

            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(0, 1), '>', color));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(1, 1), 'O', color));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(2, 1), '<', color));

            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(0, 2), '/', color));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(2, 2), '\\', color));
        }
        #endregion

        #region Properties
        public sealed override Sprite Body { get; }
        #endregion
    }
}
