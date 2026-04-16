using LvivPK01GameEngine;

namespace Gun_Fight
{
    public class RightPlayer : TangibleGameObject 
    {
        #region Constrcutors
        public RightPlayer(Point location)
        {
            Location = location;

            Body = new Sprite();
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(2, 0), ' ', ConsoleColor.Black, ConsoleColor.Yellow));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(1, 1), ' ', ConsoleColor.Black, ConsoleColor.Yellow));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(2, 1), ' ', ConsoleColor.Black, ConsoleColor.Yellow));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(3, 1), ' ', ConsoleColor.Black, ConsoleColor.Yellow));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(2, 2), '*', ConsoleColor.Black, ConsoleColor.White));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(2, 3), ' ', ConsoleColor.Black, ConsoleColor.Yellow));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(3, 3), ' ', ConsoleColor.Black, ConsoleColor.Yellow));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(4, 3), ' ', ConsoleColor.Black, ConsoleColor.Yellow));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(1, 3), ' ', ConsoleColor.Black, ConsoleColor.Yellow));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(0, 3), '-', ConsoleColor.Black, ConsoleColor.Red));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(-1, 3), '<', ConsoleColor.Black, ConsoleColor.Red));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(1, 4), ' ', ConsoleColor.Black, ConsoleColor.Yellow));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(3, 4), ' ', ConsoleColor.Black, ConsoleColor.Yellow));



        }
        #endregion

        #region Overrides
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
            Cooldown--;
            if (Cooldown < 0) Cooldown = 0;
            
            var key = ConsoleGame.KeyboardManager.PeekKey();
            if (key != null)
            {
                if (key.Value.Key == ConsoleKey.UpArrow)
                {
                    ConsoleGame.KeyboardManager.ReadKey();
                    var location = Location.Move(DirectionEnum.Up);
                    if (Body.IsFullyValidAtLocation(location)) Location = location;
                }
                if (key.Value.Key == ConsoleKey.DownArrow)
                {
                    ConsoleGame.KeyboardManager.ReadKey();
                    var location = Location.Move(DirectionEnum.Down);
                    if (Body.IsFullyValidAtLocation(location)) Location = location;
                }
                if (key.Value.Key == ConsoleKey.LeftArrow && Cooldown == 0)
                {
                    ConsoleGame.KeyboardManager.ReadKey();
                    Cooldown = 20;

                    var bullet = new Bullet(Location.Move(DirectionEnum.Left).Move(DirectionEnum.Down, 3), DirectionEnum.Left);
                    GunFightGame.Current!.GameObjects.Add(bullet);
                }
            }
        }
        #endregion
    
        #region Properties
        public Point Location { get; set; }
        public Sprite Body { get; }
        
        protected int Cooldown { get; set; }
        #endregion
    }
}

