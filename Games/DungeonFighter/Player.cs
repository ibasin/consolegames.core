using LvivPK01GameEngine;

namespace DungeonFighter
{
    public class Player : TangibleGameObject
    {
        #region Constructors
        public Player (Point location)
        {
            Location = location;
            // 0
            //[ ]
            // "
            var foreground = ConsoleColor.Red;
            var background = ConsoleColor.Black;
            RightBody = new Sprite();
            RightBody.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(1, 0), '0', foreground, background));
            RightBody.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(1, 1), '▇', foreground, background));
            RightBody.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(1, 2), '"', foreground, background));

            LeftBody = new Sprite();
            LeftBody.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(1, 0), '0', foreground, background));
            LeftBody.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(1, 1), '▇', foreground, background));
            LeftBody.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(1, 2), '"', foreground, background));

            DownBody = new Sprite();
            DownBody.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(1, 0), '0', foreground, background));
            DownBody.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(0, 1), '{', foreground, background));
            DownBody.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(1, 1), '▇', foreground, background));
            DownBody.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(2, 1), '}', foreground, background));
            DownBody.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(1, 2), '"', foreground, background));

            UpBody = new Sprite();
            UpBody.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(1, 0), 'O', foreground, background));
            UpBody.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(0, 1), '{', foreground, background));
            UpBody.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(1, 1), '▇', foreground, background));
            UpBody.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(2, 1), '}', foreground, background));
            UpBody.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(1, 2), '"', foreground, background));

            Body = DownBody;
        }
        #endregion
        #region Methods
        public override void Draw()
        {
            Body.Draw(Location);
        }

        public override void Erase()
        {
            Body.Erase(Location, ConsoleColor.Black);
        }

        public override void Update()
        {
            while (true)
            {
                Cooldown--;
                var key = DungeonFighterGame.KeyboardManager.ReadKey();

                if (key == null) break;

                var location = Location;
                if (key.Value.Key == ConsoleKey.RightArrow)
                {
                    location = Location.Move(DirectionEnum.Right);
                    Body = RightBody;
                    Direction = DirectionEnum.Right;
                }

                if (key.Value.Key == ConsoleKey.LeftArrow)
                {
                    location = Location.Move(DirectionEnum.Left);
                    Body = LeftBody;
                    Direction = DirectionEnum.Left; 
                }

                if (key.Value.Key == ConsoleKey.UpArrow)
                {
                    location = Location.Move(DirectionEnum.Up);
                    Body = UpBody;
                    Direction = DirectionEnum.Up;
                }

                if (key.Value.Key == ConsoleKey.DownArrow)
                {
                    location = Location.Move(DirectionEnum.Down);
                    Body = DownBody;
                    Direction = DirectionEnum.Down;
                }
                
                if (key.Value.Key == ConsoleKey.Spacebar && Cooldown <= 0)
                {
                    Cooldown = 35;

                    var arrow = new Arrow(Location, Direction);
                    DungeonFighterGame.Current!.GameObjects.Add(arrow);
                }

                if (Body.IsFullyValidAtLocation(location)) Location = location;
            }
        }
        #endregion
        #region Properties
        public Point Location { get; set; }
        public Sprite Body { get; set; }
        public Sprite UpBody { get; }
        public Sprite DownBody { get; }
        public Sprite RightBody { get; }
        public Sprite LeftBody { get; }
        public DirectionEnum Direction { get; set; }
        protected int Cooldown { get; set; }
        #endregion
    }
}
