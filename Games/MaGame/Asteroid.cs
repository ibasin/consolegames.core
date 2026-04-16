using LvivPK01GameEngine;

namespace Asteroids
{
    public class Asteroid : TangibleGameObject
    {
        #region Constructor
        public Asteroid(Point location)
        {
            Location = location;
            X = Location.X;
            Y = Location.Y;

            VX = 0.5;
            VY = -1;

            Body = new Sprite();
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(0, 0), '*', ConsoleColor.Black, ConsoleColor.White));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(0, 1), '*', ConsoleColor.Black, ConsoleColor.White));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(0, 2), '*', ConsoleColor.Black, ConsoleColor.Gray));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(1, 0), '*', ConsoleColor.Black, ConsoleColor.White));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(1, 1), '*', ConsoleColor.Black, ConsoleColor.White));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(1, 2), '*', ConsoleColor.Black, ConsoleColor.White));
        }

        public static Asteroid CreateAtRandomLocation()
        {
            Point location;
            do
            {
                location = Point.CreateRandom();
            }
            while (AsteroidGame.Current!.Ship.IsPartOfShip(location));

            return new Asteroid(location);
        }
        #endregion
         
        #region Overrides
        public override void Update()
        {
            ConsoleGame.KeyboardManager.PeekKey();
            //var key = ConsoleGame.KeyboardManager.PeekKey();

            X += VX;
            Y += VY;

            Location = new Point((int)Math.Round(X), (int)Math.Round(Y));

            if (Location.Violations.XPlusViolation || Location.Violations.XMinusViolation)
            {
                Location = Location.CorrectViolations();
                VX = -VX;
            }

            if (Location.Violations.YPlusViolation || Location.Violations.YMinusViolation)
            {
                Location = Location.CorrectViolations();
                VY = -VY;
            }

            if (Body.IsCollidingAtLocation(Location, AsteroidGame.Current!.Ship.Location)) throw new GameOverException($"Your score was {AsteroidGame.Current.Score.Iteration}. Get good or Get lost.");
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
        public Point Location { get; set; }
        public Sprite Body { get; }

        public double X { get; set; }
        public double Y { get; set; }

        // ReSharper disable InconsistentNaming
        public double VX { get; set; }
        public double VY { get; set; }
        // ReSharper restore InconsistentNaming
        #endregion
        }
    }





