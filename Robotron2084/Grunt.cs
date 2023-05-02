using LvivPK01GameEngine;

namespace Robotron2084
{
    public class Grunt : TangibleGameObject
    {
        #region Constructors
        public Grunt(Point location)
        {
            Location = location;

            // @
            // ᐱ
            Body = new Sprite();
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(0, 0), '@', ConsoleColor.Yellow));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(0, 1), 'ᐱ', ConsoleColor.Red));
        }
        public static Grunt CreateAtRandomLocationAwayFromPlayer()
        {
            while (true)
            {
                var location = Point.CreateRandom();

                var player = RobotronGame.Current!.Player;
                var dx = location.X - (player.Location.X + 1);
                var dy = location.Y - (player.Location.Y + 1);

                if (Math.Sqrt(dx*dx + dy*dy) >= 20) return new Grunt(location);
            }
        }
        #endregion

        #region Overrides
        public override void Update()
        {
            var player = RobotronGame.Current!.Player;

            if (Body.IsCollidingAtLocation(Location, player.Body, player.Location))
            {
                throw new GameOverException("You were eaten! You lose!");
            }

            var dx = Location.X - (player.Location.X + 1);
            var dy = Location.Y - (player.Location.Y + 1);

            Point location;
            if (Math.Abs(dx) > Math.Abs(dy))
            {
                //our horizontal distance to player is greater than vertical
                if (dx < 0) location = Location.Move(DirectionEnum.Right);
                else location = Location.Move(DirectionEnum.Left);
            }
            else
            {
                //our vertical distance to player is greater than horizontal
                if (dy < 0) location = Location.Move(DirectionEnum.Down);
                else location = Location.Move(DirectionEnum.Up);
            }
            Location = location;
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
