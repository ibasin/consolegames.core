using LvivPK01GameEngine;

namespace Y3Demo;

public class Star : TangibleGameObject
{
    #region Constructors
    public Star(Point location)
    {
        Location = location;

        //  ᗑ
        // ᗕ0ᗒ
        //  ᗐ
        Body = new Sprite();

        Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(1, 0), 'ᗑ', ConsoleColor.Gray));
        
        Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(0, 1), 'ᗕ', ConsoleColor.Gray));
        Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(1, 1), '0', ConsoleColor.Blue));
        Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(2, 1), 'ᗒ', ConsoleColor.Gray));

        Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(1, 2), 'ᗐ', ConsoleColor.Gray));
    }
    #endregion

    #region Overrides
    public override void Update()
    {
        var key = Game.KeyboardManager.ReadKey();
        Point newLocation;
        if (key != null)
        {
            if (key.Value.Key == ConsoleKey.RightArrow)
            {
                newLocation = Location.Move(DirectionEnum.Right);
                if (Body.IsFullyValidAtLocation(newLocation)) Location = newLocation;
            }
            else if (key.Value.Key == ConsoleKey.LeftArrow)
            {
                newLocation = Location.Move(DirectionEnum.Left);
                if (Body.IsFullyValidAtLocation(newLocation)) Location = newLocation;
            }
            else if (key.Value.Key == ConsoleKey.UpArrow)
            {
                newLocation = Location.Move(DirectionEnum.Up);
                if (Body.IsFullyValidAtLocation(newLocation)) Location = newLocation;
            }
            else if (key.Value.Key == ConsoleKey.DownArrow)
            {
                newLocation = Location.Move(DirectionEnum.Down);
                if (Body.IsFullyValidAtLocation(newLocation)) Location = newLocation;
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

    public Sprite Body { get; set; }
    #endregion
}