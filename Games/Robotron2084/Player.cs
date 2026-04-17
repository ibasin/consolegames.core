using LvivPK01GameEngine;

namespace Robotron2084;

public class Player : TangibleGameObject
{
    #region Constructors
    public Player(Point location)
    {
        Location = location;

        //  0
        // /O\ 
        // / \  ᐱ 
        Body = new ConsoleSprite();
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
                var location = Location.Move(Go.Up);
                if (Body.IsFullyValidAtLocation(location)) Location = location;
            }
            else if (key.Value.Key == ConsoleKey.A)
            {
                var location = Location.Move(Go.Left);
                if (Body.IsFullyValidAtLocation(location)) Location = location;
            }
            else if (key.Value.Key == ConsoleKey.S)
            {
                var location = Location.Move(Go.Down);
                if (Body.IsFullyValidAtLocation(location)) Location = location;
            }
            else if (key.Value.Key == ConsoleKey.D)
            {
                var location = Location.Move(Go.Right);
                if (Body.IsFullyValidAtLocation(location)) Location = location;
            }
            else if (key.Value.Key == ConsoleKey.Q)
            {
                var location = Location.Move(Go.Up).Move(Go.Left);
                if (Body.IsFullyValidAtLocation(location)) Location = location;
            }
            else if (key.Value.Key == ConsoleKey.E)
            {
                var location = Location.Move(Go.Up).Move(Go.Right);
                if (Body.IsFullyValidAtLocation(location)) Location = location;
            }
            else if (key.Value.Key == ConsoleKey.Z)
            {
                var location = Location.Move(Go.Down).Move(Go.Left);
                if (Body.IsFullyValidAtLocation(location)) Location = location;
            }
            else if (key.Value.Key == ConsoleKey.X)
            {
                var location = Location.Move(Go.Down).Move(Go.Right);
                if (Body.IsFullyValidAtLocation(location)) Location = location;
            }
            else if (key.Value.Key == ConsoleKey.I)
            {
                var location = Location.Move(Go.Right).Move(Go.Up);
                var bullet = new Bullet(location, Go.Up);
                RobotronGame.Current!.GameObjects.Add(bullet);
            }
            else if (key.Value.Key == ConsoleKey.J)
            {
                var location = Location.Move(Go.Down).Move(Go.Left);
                var bullet = new Bullet(location, Go.Left);
                RobotronGame.Current!.GameObjects.Add(bullet);
            }
            else if (key.Value.Key == ConsoleKey.L)
            {
                var location = Location.Move(Go.Down).Move(Go.Right, 3);
                var bullet = new Bullet(location, Go.Right);
                RobotronGame.Current!.GameObjects.Add(bullet);
            }
            else if (key.Value.Key == ConsoleKey.K)
            {
                var location = Location.Move(Go.Right).Move(Go.Down, 3);
                var bullet = new Bullet(location, Go.Down);
                RobotronGame.Current!.GameObjects.Add(bullet);
            }
            else if (key.Value.Key == ConsoleKey.U)
            {
                var location = Location;
                var bullet = new Bullet(location, Go.Up, Go.Left);
                RobotronGame.Current!.GameObjects.Add(bullet);
            }
            else if (key.Value.Key == ConsoleKey.O)
            {
                var location = Location.Move(Go.Right, 2);
                var bullet = new Bullet(location, Go.Up, Go.Right);
                RobotronGame.Current!.GameObjects.Add(bullet);
            }
            else if (key.Value.Key == ConsoleKey.M)
            {
                var location = Location.Move(Go.Down, 2);
                var bullet = new Bullet(location, Go.Down, Go.Left);
                RobotronGame.Current!.GameObjects.Add(bullet);
            }
            else if (key.Value.Key == ConsoleKey.OemComma)
            {
                var location = Location.Move(Go.Down, 2).Move(Go.Right, 2);
                var bullet = new Bullet(location, Go.Down, Go.Right);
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
    public ConsoleSprite Body { get; }
    #endregion
}