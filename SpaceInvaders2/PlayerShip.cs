using LvivPK01GameEngine;

namespace SpaceInvaders2;

public class PlayerShip : TangibleGameObject
{
    #region Constructors
    public PlayerShip(Point location)
    {
        Location = location;

        Body = new Sprite();
        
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
