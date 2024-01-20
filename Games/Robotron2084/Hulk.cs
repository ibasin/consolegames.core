using LvivPK01GameEngine;

namespace Robotron2084
{
    internal class Hulk : AnimateEnemy
    {
        #region Constructors
        public Hulk(Point location)
        {
            Location = location;
            IsDestructible = false;

            //   0
            // /[X]\
            //  / \
            Body = new Sprite();
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(2, 0), '0', ConsoleColor.Yellow));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(0, 1), '/', ConsoleColor.White));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(1, 1), '[', ConsoleColor.Green));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(2, 1), 'X', ConsoleColor.Green));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(3, 1), ']', ConsoleColor.Green));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(4, 1), '\\', ConsoleColor.White));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(1, 2), '/', ConsoleColor.Red));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(3, 2), '\\', ConsoleColor.Red));
        }

        public static Hulk CreateAtRandomLocationAwayFromPlayer(int minSpawnDistance)
        {
            while (true)
            {
                var location = Point.CreateRandom();

                var player = RobotronGame.Current!.Player;
                var dx = location.X - (player.Location.X + 1);
                var dy = location.Y - (player.Location.Y + 1);

                if (Math.Sqrt(dx * dx + dy * dy) >= minSpawnDistance) return new Hulk(location);
            }
        }
        #endregion

        #region Overrides
        public override void Update()
        {
            if (ToDelete) return;
            //IsHulkShot = false;

            var player = RobotronGame.Current!.Player;

            if (Body.IsCollidingAtLocation(Location, player.Body, player.Location))
            {
                throw new GameOverException("A Hulk got you! You lose!");
            }

            var dx = Location.X - (player.Location.X + 1);
            var dy = Location.Y - (player.Location.Y + 1);

            if (DirectionCooldown <= 0)
            {
                //if (IsHulkShot == true)
                //{
                //    if (dx < 0) CurrentDirection = DirectionEnum.Left;
                //    else CurrentDirection = DirectionEnum.Right;

                //    if (dy < 0) CurrentDirection = DirectionEnum.Up;
                //    else CurrentDirection = DirectionEnum.Down;
                //}

                if (Math.Abs(dx) > Math.Abs(dy))
                {
                    //our horizontal distance to player is greater than vertical
                    if (dx < 0) CurrentDirection = DirectionEnum.Right;
                    else CurrentDirection = DirectionEnum.Left;
                }
                else
                {
                    //our vertical distance to player is greater than horizontal
                    if (dy < 0) CurrentDirection = DirectionEnum.Down;
                    else CurrentDirection = DirectionEnum.Up;
                }

                DirectionCooldown = RobotronGame.Rnd.Next(6);
            }
            else
            {
                DirectionCooldown--;
            }


            if (MoveCooldown <= 0)
            {
                var location = Location.Move(CurrentDirection);
                Location = location;
                MoveCooldown = RobotronGame.Rnd.Next(10);
            }
            else
            {
                MoveCooldown--;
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

        public DirectionEnum CurrentDirection { get; set; }
        public int DirectionCooldown { get; set; }
        public int MoveCooldown { get; set; }

        //public bool IsHulkShot { get; set; }
        #endregion
    }
}
