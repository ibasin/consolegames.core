using LvivPK01GameEngine;

namespace FlappyBird
{
    public class Bird : TangibleGameObject
    {
        #region Constructors
        public Bird(Point location)
        {
            #region Sprite
            Body = new Sprite();
            //body 
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(1, 0), ' ', ConsoleColor.Yellow, ConsoleColor.Yellow));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(2, 0), ' ', ConsoleColor.Yellow, ConsoleColor.Yellow));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(3, 0), ' ', ConsoleColor.Yellow, ConsoleColor.Yellow));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(3, 0), '@', ConsoleColor.Red, ConsoleColor.Yellow));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(4, 0), '>', ConsoleColor.Red));
            #endregion

            #region Location
            Location = location;
            #endregion
        }

        #region overrides
        public override void Draw()
        {
            Body.Draw(Location);
        }
        public override void Update()
        {
            while (true)
            {
                var key = FlappyBirdGame.KeyboardManager.ReadKey();
                if (!key.HasValue) break;
                if (key.Value.Key == ConsoleKey.Spacebar)
                {
                       VerticalSpeed -= 1;
                }
            }

            VerticalSpeed += VerticalAccel;
            var location = Location.Move(DirectionEnum.Down, (int)Math.Round(VerticalSpeed));

            if (Body.IsFullyValidAtLocation(location)) Location = location;
        }
        public override void Erase()
        {
            Body.Erase(Location, ConsoleColor.Black);
        }
        #endregion


        #endregion
        public Point Location { get; protected set; }
        public Sprite Body { get; }
        public double VerticalSpeed { get; protected set; }

        public const double VerticalAccel = 0.2;

    }
}


 

