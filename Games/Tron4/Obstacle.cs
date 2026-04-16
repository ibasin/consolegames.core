using LvivPK01GameEngine;

namespace Tron4
{
    public class Obstacle : TangibleGameObject
    {
        #region Constrcutors
        public Obstacle(Point location)
        {
            Location = location;

            Body = new Sprite();
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(Point.Zero, ' ', ConsoleColor.Red, ConsoleColor.DarkRed));
        }
        public static Obstacle CreateRandom()
        {
            var location = new Point(ConsoleGame.Rnd.Next(Console.WindowWidth + 2 - 3) + 1, ConsoleGame.Rnd.Next(Console.WindowHeight - 2 - 3 - 3) + 1);
            return new Obstacle(location);
        }
        public static Obstacle GrowFromLocation(Point location)
        {
            return new Obstacle(location.Move(DirectionEnum.Left).Move(DirectionEnum.Up, 2));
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