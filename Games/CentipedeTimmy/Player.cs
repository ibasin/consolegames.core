
using LvivPK01GameEngine;

namespace CentipedeTimmy
{
    public class Player : TangibleGameObject
    {
        #region Constructor
        public Player(Point location)
        {
            Location = location;

            Body = new Sprite();
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(1, 0), ' ', ConsoleColor.Black, ConsoleColor.Green));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(0, 1), ' ', ConsoleColor.Black, ConsoleColor.Green));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(1, 1), ' ', ConsoleColor.Black, ConsoleColor.Green));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(2, 1), ' ', ConsoleColor.Black, ConsoleColor.Green));

        }
        #endregion

        #region Overrides
        public override void Update()
        {
            Cooldown--;
            if (Cooldown < 0) Cooldown = 0;
            
            while (true)
            {
                var key = CentipedeGame.KeyboardManager.ReadKey();

                if (key == null) break;

                if (key.Value.Key == ConsoleKey.RightArrow)
                {
                    var location = Location.Move(DirectionEnum.Right);
                    if (Body.IsFullyValidAtLocation(location)) Location = location;
                }

                if (key.Value.Key == ConsoleKey.LeftArrow)
                {
                    var location = Location.Move(DirectionEnum.Left);
                    if (Body.IsFullyValidAtLocation(location)) Location = location;
                }

                if (key.Value.Key == ConsoleKey.Spacebar && Cooldown == 0)
                {
                    Cooldown = 10;

                    var bullet = new Bullet(Location.Move(DirectionEnum.Right).Move(DirectionEnum.Up));
                    CentipedeGame.Current!.GameObjects.Add(bullet);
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

        protected int Cooldown { get; set; }
        #endregion
    }
}
