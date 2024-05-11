using LvivPK01GameEngine;

namespace DotDemo
{
    public class Frog : TangibleGameObject
    {
        #region Constructors
        public Frog(Point location)
        {
            Location = location;
            Body = new Sprite();
            
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(0, 0), 'o', ConsoleColor.Red, ConsoleColor.Green));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(2, 0), 'O', ConsoleColor.Red, ConsoleColor.Green));

            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(0, 1), ' ', ConsoleColor.Red, ConsoleColor.Green));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(1, 1), 'U', ConsoleColor.Black, ConsoleColor.Green));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(2, 1), ' ', ConsoleColor.Red, ConsoleColor.Green));

            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(0, 2), '>', ConsoleColor.Black, ConsoleColor.Green));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(1, 2), ' ', ConsoleColor.Red, ConsoleColor.Green));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(2, 2), '<', ConsoleColor.Black, ConsoleColor.Green));
        }
        #endregion

        #region Overrides
        public override void Update()
        {
            var key = Game.KeyboardManager.ReadKey();
            if (key != null)
            {
                if (key.Value.Key == ConsoleKey.RightArrow) Location = Location.Move(DirectionEnum.Right);
                if (key.Value.Key == ConsoleKey.LeftArrow) Location = Location.Move(DirectionEnum.Left);
                if (key.Value.Key == ConsoleKey.DownArrow) Location = Location.Move(DirectionEnum.Down);
                if (key.Value.Key == ConsoleKey.UpArrow) Location = Location.Move(DirectionEnum.Up);
            }

            foreach (var gameObject in FlyDemoGame.Current!.GameObjects)
            {
                if (gameObject is Fly)
                {
                    var fly = (Fly)gameObject;
                    if (Body.IsCollidingAtLocation(Location, fly.Location))
                    {
                        fly.ToDelete = true;
                        FlyDemoGame.Current.Score++;
                        if (FlyDemoGame.Current.Score >= 50) throw new GameOverException("You won!");
                    }
                }
            }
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
        #endregion
    }
}
