using LvivPK01GameEngine;

namespace DotDemo
{
    public class DragonFly : TangibleGameObject
    {
        #region Constructors
        public DragonFly(Point location)
        {
            Location = location;
            Body = new Sprite();

            var wingColor = ConsoleColor.Gray;
            var bodyColor = ConsoleColor.Green;

            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(0, 0), '=', wingColor));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(1, 0), '=', wingColor));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(2, 0), '|', bodyColor));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(3, 0), '=', wingColor));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(4, 0), '=', wingColor));

            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(2, 1), '|', bodyColor));
        }
        #endregion

        #region Overrides
        public override void Update()
        {
            while (true)
            {
                var key = ConsoleGame.KeyboardManager.ReadKey();
                if (key != null)
                {
                    Point location = Location;
                    if (key.Value.Key == ConsoleKey.RightArrow) location = location.Move(DirectionEnum.Right);
                    if (key.Value.Key == ConsoleKey.LeftArrow) location = location.Move(DirectionEnum.Left);
                    if (key.Value.Key == ConsoleKey.DownArrow) location = location.Move(DirectionEnum.Down);
                    if (key.Value.Key == ConsoleKey.UpArrow) location = location.Move(DirectionEnum.Up);
                    if (Body.IsFullyValidAtLocation(location)) Location = location;

                    if (key.Value.Key == ConsoleKey.Spacebar)
                    {
                        var bullet = new Bullet(Location.Move(DirectionEnum.Right, 2));
                        FlyDemoGame.Current!.GameObjects.Add(bullet);
                    }
                }
                else
                {
                    break;
                }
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

                if (gameObject is BigInsect)
                {
                    var bigInsect = (BigInsect)gameObject;
                    if (Body.IsCollidingAtLocation(Location, bigInsect.Body, bigInsect.Location))
                    {
                        throw new GameOverException("ConsoleGame over! You lost!");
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
