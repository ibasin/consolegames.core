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
        public static Mushroom CreateRandom()
        {
            var location = new Point(ConsoleGame.Rnd.Next(Console.WindowWidth - 2 - 3) + 1, ConsoleGame.Rnd.Next(Console.WindowHeight - 2 - 3 - 3) + 1);
            return new Mushroom(location);
        }
        public static Mushroom GrowFromLocation(Point location)
        {
            return new Mushroom(location.Move(DirectionEnum.Left).Move(DirectionEnum.Up, 2));
        }
        #endregion

        #region Overrides
        public override void Update()
        {
            //Location = Location.Move(DirectionEnum.Right);
        }
        public override void Draw()
        {
            if (!HasBeenDrawn)
            {
                Body.Draw(Location);
                HasBeenDrawn = true;
            }
        }
        public override void Erase()
        {
            if (ToDelete) Body.Erase(Location, ConsoleColor.Black);
        }
        #endregion

        #region Properties
        public Point Location { get; set; }
        public Sprite Body { get; }

        protected bool HasBeenDrawn { get; set; }
        #endregion
    }
}
