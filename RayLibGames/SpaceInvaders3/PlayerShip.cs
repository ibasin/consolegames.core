using LvivPK01GameEngine;

namespace SpaceInvaders3
{
    public class PlayerShip : TangibleGameObject
    {
        #region Constructors
        public PlayerShip(Point location)
        {
            Location = location;

            Body = new ConsoleSprite();

            //Line 0
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(2, 0), 'ᗑ', ConsoleColor.Blue));

            //Line 1
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(2, 1), ' ', ConsoleColor.Blue, ConsoleColor.Blue));

            //Line 2
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(0, 2), '|', ConsoleColor.Blue));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(1, 2), '/', ConsoleColor.Blue));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(2, 2), ' ', ConsoleColor.Blue, ConsoleColor.Blue));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(3, 2), '\\', ConsoleColor.Blue));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(4, 2), '|', ConsoleColor.Blue));
        }
        #endregion

        #region Overrides
        public override void Update()
        {
            MissileCooldown--;
            if (MissileCooldown < 0) MissileCooldown = 0;

            while (true)
            {
                var key = ConsoleGame.KeyboardManager.ReadKey();
                if (key == null) break;

                var location = Location;

                if (key.Value.Key == ConsoleKey.RightArrow) location = Location.Move(DirectionEnum.Right);
                if (key.Value.Key == ConsoleKey.LeftArrow) location = Location.Move(DirectionEnum.Left);
                //if (key.Value.Key == ConsoleKey.Spacebar && MissileCooldown == 0)
                //{
                //    var missile1 = new Missile(Location.Move(DirectionEnum.Down), DirectionEnum.Up);
                //    SpaceInvadersGame.Current!.GameObjects.Add(missile1);

                //    var missile2 = new Missile(Location.Move(DirectionEnum.Down).Move(DirectionEnum.Right, 4), DirectionEnum.Up);
                //    SpaceInvadersGame.Current.GameObjects.Add(missile2);

                //    MissileCooldown = 4;
                //}

                if (Body.IsFullyValidAtLocation(location)) Location = location;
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
        public ConsoleSprite Body { get; }

        protected int MissileCooldown { get; set; }
        #endregion
    }

}
