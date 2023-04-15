using LvivPK01GameEngine;

namespace CentipedeTimmy
{
    public class Mushroom : TangibleGameObject
    {
        #region Constrcutors
        public Mushroom(Point location)
        {
            Location = location;

            Body = new Sprite();
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(Point.Zero, ' ', ConsoleColor.Black, ConsoleColor.DarkRed));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(1, 0), ' ', ConsoleColor.Black, ConsoleColor.DarkRed));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(2, 0), ' ', ConsoleColor.Black, ConsoleColor.DarkRed));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(1, 1), ' ', ConsoleColor.Black, ConsoleColor.Gray));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(1, 2), ' ', ConsoleColor.Black, ConsoleColor.Gray));
        }
        #endregion

        #region Overrides
        public override void Update()
        {
            Location = Location.Move(DirectionEnum.Right, 1);
        }
        public override void Draw()
        {
            Body.Draw(Location);
        }
        public override void Erase()
        {
            Body.Erase(Location, ConsoleColor.Black);
        }
        #endregion

        #region Properties
        protected Point Location { get; set; }
        protected Sprite Body { get; }
        #endregion
    }
}
