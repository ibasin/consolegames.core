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
            Body = new GraphicSprite(Raylib.LoadTexture("player.png"), 0.25f);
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
                    var missileForSizing = new Missile(Point.Zero, Go.Up);
                    
                    var missile1 = new Missile(Location.Move(Go.Right, Body.Size.X/4 - missileForSizing.Body.Size.X/2).Move(Go.Down, Body.Size.Y / 2), Go.Up);
                    SpaceInvadersGame.Current!.GameObjects.Add(missile1);

                    var missile2 = new Missile(Location.Move(Go.Right, Body.Size.X * 3 / 4 - missileForSizing.Body.Size.X / 2).Move(Go.Down, Body.Size.Y / 2), Go.Up);
                    SpaceInvadersGame.Current.GameObjects.Add(missile2);

                    MissileCooldown = 40;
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
