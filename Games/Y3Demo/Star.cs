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
        Body = new ConsoleSprite();

        //Line 1
        Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(1, 0), 'ᗑ', ConsoleColor.Gray));
        
        //Line 2
        Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(0, 1), 'ᗕ', ConsoleColor.Gray));
        Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(1, 1), '0', ConsoleColor.Blue));
        Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(2, 1), 'ᗒ', ConsoleColor.Gray));

        //Line 3
        Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(1, 2), 'ᗐ', ConsoleColor.Gray));
    }
    #endregion

    #region Overrides
    public override void Update()
    {
        var key = ConsoleGame.KeyboardManager.ReadKey();
        if (key != null)
        {
            var newLocation = Location;

            if (key.Value.Key == ConsoleKey.RightArrow) newLocation = Location.Move(DirectionEnum.Right);
            if (key.Value.Key == ConsoleKey.LeftArrow) newLocation = Location.Move(DirectionEnum.Left);
            if (key.Value.Key == ConsoleKey.UpArrow) newLocation = Location.Move(DirectionEnum.Up);
            if (key.Value.Key == ConsoleKey.DownArrow) newLocation = Location.Move(DirectionEnum.Down);

            if (Body.IsFullyValidAtLocation(newLocation)) Location = newLocation;
        }
        ConsoleGame.KeyboardManager.ClearBuffer();

        //this version is when you want to process all keypresses 
        //while (true)
        //{
        //    var key = ConsoleGame.KeyboardManager.ReadKey();
        //    if (key != null)
        //    {
        //        var newLocation = Location;

        //        if (key.Value.Key == ConsoleKey.RightArrow) newLocation = Location.Move(DirectionEnum.Right);
        //        if (key.Value.Key == ConsoleKey.LeftArrow) newLocation = Location.Move(DirectionEnum.Left);
        //        if (key.Value.Key == ConsoleKey.UpArrow) newLocation = Location.Move(DirectionEnum.Up);
        //        if (key.Value.Key == ConsoleKey.DownArrow) newLocation = Location.Move(DirectionEnum.Down);

        //        if (Body.IsFullyValidAtLocation(newLocation)) Location = newLocation;
        //    }
        //    else
        //    {
        //        break;
        //    }
        //}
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

    public ConsoleSprite Body { get; set; }
    #endregion
}