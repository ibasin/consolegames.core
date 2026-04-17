using LvivPK01GameEngine;
using Raylib_cs;

namespace SpaceInvaders3
{
    public class PlayerShip : TangibleGameObject
    {
        #region Constructors
        public PlayerShip(Point location)
        {
            Location = location;
            Body = new GraphicSprite(Raylib.LoadTexture("Resources/player.png"), 0.28f);
        }
        #endregion

        #region Overrides
        public override void Update()
        {
            MissileCooldown--;
            if (MissileCooldown < 0) MissileCooldown = 0;

            while (true)
            {
                var key = GraphicGame.KeyboardManager.ReadKey();
                if (key == KeyboardKey.Null) break;

                var location = Location;

                if (key == KeyboardKey.Right) location = Location.Move(Go.Right);
                if (key == KeyboardKey.Left) location = Location.Move(Go.Left);
                if (key== KeyboardKey.Space && MissileCooldown == 0)
                {
                    var missile1 = new Missile(Point.Zero, Go.Up);
                    missile1.Location = Location.Move(Go.Right, Body.Size.X/4 - missile1.Body.Size.X/2).Move(Go.Down, Body.Size.Y / 2);
                    SpaceInvadersGame.Current.GameObjects.Add(missile1);

                    var missile2 = new Missile(Point.Zero, Go.Up);
                    missile2.Location = Location.Move(Go.Right, Body.Size.X * 3 / 4 - missile2.Body.Size.X / 2).Move(Go.Down, Body.Size.Y / 2);
                    SpaceInvadersGame.Current.GameObjects.Add(missile2);

                    MissileCooldown = 800;

                    SpaceInvadersGame.Current.MissileLaunch ??= Raylib.LoadSound("Resources/missile-launch.mp3");
                    SpaceInvadersGame.Current.PlaySound(SpaceInvadersGame.Current.MissileLaunch.Value);
                }

                if (Body.IsFullyValidAtLocation(location)) Location = location;
            }
        }
        public override void Draw()
        {
            Body.Draw(Location);
        }
        public override void Erase()
        {
            Body.Erase(Location, Color.Black);
        }
        #endregion

        #region Properties
        public Point Location { get; set; }
        public GraphicSprite Body { get; }

        protected int MissileCooldown { get; set; }
        #endregion
    }

}
