using LvivPK01GameEngine;

namespace SpaceInvaders2;

public class EnemyShip : TangibleGameObject
{
    #region Constructors
    public EnemyShip(Point location)
    {
        Location = location;

        Body = new Sprite();

        //Line 0
        Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(0, 0), '<', ConsoleColor.Red));
        Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(1, 0), ' ', ConsoleColor.Red, ConsoleColor.Red));
        Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(2, 0), ' ', ConsoleColor.Red, ConsoleColor.Red));
        Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(3, 0), ' ', ConsoleColor.Red, ConsoleColor.Red));
        Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(4, 0), '>', ConsoleColor.Red));

        //Line 1
        Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(1, 1), '\\', ConsoleColor.Red));
        Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(2, 1), ' ', ConsoleColor.Red, ConsoleColor.Red));
        Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(3, 1), '/', ConsoleColor.Red));

        //Line 2
        Body.PointsWithCharAndColor.Add(new PointWithCharAndColor(new Point(2, 2), 'V', ConsoleColor.Red));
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

    protected int MissileCooldown { get; set; }
    #endregion
}