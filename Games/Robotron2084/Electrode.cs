using LvivPK01GameEngine;

namespace Robotron2084
{
    public class Electrode : InanimateEnemy
    {
        #region Constructors
        public Electrode(Point location)
        {
            Location = location;

            // #
            Body = new Sprite();
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(0, 0), '#', ConsoleColor.Red));
        }

        public static Electrode CreateAtRandomLocationAwayFromPlayer(int minSpawnDistance)
        {
            while (true)
            {
                var location = Point.CreateRandom();

                var player = RobotronGame.Current!.Player;
                var dx = location.X - (player.Location.X + 1);
                var dy = location.Y - (player.Location.Y + 1);

                if (Math.Sqrt(dx*dx + dy*dy) >= minSpawnDistance) return new Electrode(location);
            }
        }
        #endregion

        #region Overrides
        public override void Update()
        {
            if (ToDelete) return;

            var player = RobotronGame.Current!.Player;

            if (Body.IsCollidingAtLocation(Location, player.Body, player.Location))
            {
                throw new GameOverException("You ran into an Electrode! You died!");
            }
        }

        public override void Draw()
        {
            if (!HasBeenDrawn)
            {
                Body.Draw(Location);
                HasBeenDrawn = true;
            }
        }
        public override void InternalErase()
        {
            Body.Erase(Location, ConsoleColor.Black);
        }
        #endregion

        #region Properties
        public Point Location { get; private set; }
        public Sprite Body { get; set; }

        protected bool HasBeenDrawn { get; set; } = false;
        #endregion

    }
}
