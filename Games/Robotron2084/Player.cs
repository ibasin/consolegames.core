using LvivPK01GameEngine;

namespace Robotron2084
{
    public class Player : TangibleGameObject
    {
        #region Constructors
        public Player(Point location)
        {
            Location = location;

            //  0
            // /O\ 
            // / \  ᐱ 
            Body = new Sprite();
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(1, 0), '0', ConsoleColor.Red));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(0, 1), '/', ConsoleColor.Red));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(1, 1), 'O', ConsoleColor.White));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(2, 1), '\\', ConsoleColor.Red));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(0, 2), '/', ConsoleColor.White));
            Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(2, 2), '\\', ConsoleColor.White));
        }
        #endregion

        #region Overrides
        public override void Update()
        {
            while (true)
            {
                var key = RobotronGame.KeyboardManager.ReadKey();

                if (key == null) break;

                if (key.Value.Key == ConsoleKey.W)
                {
                    var location = Location.Move(DirectionEnum.Up);
                    if (Body.IsFullyValidAtLocation(location)) Location = location;
                }
                else if (key.Value.Key == ConsoleKey.A)
                {
                    var location = Location.Move(DirectionEnum.Left);
                    if (Body.IsFullyValidAtLocation(location)) Location = location;
                }
                else if (key.Value.Key == ConsoleKey.S)
                {
                    var location = Location.Move(DirectionEnum.Down);
                    if (Body.IsFullyValidAtLocation(location)) Location = location;
                }
                else if (key.Value.Key == ConsoleKey.D)
                {
                    var location = Location.Move(DirectionEnum.Right);
                    if (Body.IsFullyValidAtLocation(location)) Location = location;
                }
                else if (key.Value.Key == ConsoleKey.Q)
                {
                    var location = Location.Move(DirectionEnum.Up).Move(DirectionEnum.Left);
                    if (Body.IsFullyValidAtLocation(location)) Location = location;
                }
                else if (key.Value.Key == ConsoleKey.E)
                {
                    var location = Location.Move(DirectionEnum.Up).Move(DirectionEnum.Right);
                    if (Body.IsFullyValidAtLocation(location)) Location = location;
                }
                else if (key.Value.Key == ConsoleKey.Z)
                {
                    var location = Location.Move(DirectionEnum.Down).Move(DirectionEnum.Left);
                    if (Body.IsFullyValidAtLocation(location)) Location = location;
                }
                else if (key.Value.Key == ConsoleKey.X)
                {
                    var location = Location.Move(DirectionEnum.Down).Move(DirectionEnum.Right);
                    if (Body.IsFullyValidAtLocation(location)) Location = location;
                }
                else if (key.Value.Key == ConsoleKey.I)
                {
                    var location = Location.Move(DirectionEnum.Right).Move(DirectionEnum.Up);
                    var bullet = new Bullet(location, DirectionEnum.Up);
                    RobotronGame.Current!.GameObjects.Add(bullet);
                }
                else if (key.Value.Key == ConsoleKey.J)
                {
                    var location = Location.Move(DirectionEnum.Down).Move(DirectionEnum.Left);
                    var bullet = new Bullet(location, DirectionEnum.Left);
                    RobotronGame.Current!.GameObjects.Add(bullet);
                }
                else if (key.Value.Key == ConsoleKey.L)
                {
                    var location = Location.Move(DirectionEnum.Down).Move(DirectionEnum.Right, 3);
                    var bullet = new Bullet(location, DirectionEnum.Right);
                    RobotronGame.Current!.GameObjects.Add(bullet);
                }
                else if (key.Value.Key == ConsoleKey.K)
                {
                    var location = Location.Move(DirectionEnum.Right).Move(DirectionEnum.Down, 3);
                    var bullet = new Bullet(location, DirectionEnum.Down);
                    RobotronGame.Current!.GameObjects.Add(bullet);
                }
                else if (key.Value.Key == ConsoleKey.U)
                {
                    var location = Location;
                    var bullet = new Bullet(location, DirectionEnum.Up, DirectionEnum.Left);
                    RobotronGame.Current!.GameObjects.Add(bullet);
                }
                else if (key.Value.Key == ConsoleKey.O)
                {
                    var location = Location.Move(DirectionEnum.Right, 2);
                    var bullet = new Bullet(location, DirectionEnum.Up, DirectionEnum.Right);
                    RobotronGame.Current!.GameObjects.Add(bullet);
                }
                else if (key.Value.Key == ConsoleKey.M)
                {
                    var location = Location.Move(DirectionEnum.Down, 2);
                    var bullet = new Bullet(location, DirectionEnum.Down, DirectionEnum.Left);
                    RobotronGame.Current!.GameObjects.Add(bullet);
                }
                else if (key.Value.Key == ConsoleKey.OemComma)
                {
                    var location = Location.Move(DirectionEnum.Down, 2).Move(DirectionEnum.Right, 2);
                    var bullet = new Bullet(location, DirectionEnum.Down, DirectionEnum.Right);
                    RobotronGame.Current!.GameObjects.Add(bullet);
                }
                else
                {
                    //If any other key is pressed, we just ignore it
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
        #endregion
    }
}
