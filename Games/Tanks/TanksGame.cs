using LvivPK01GameEngine;

namespace Tanks;

public class TanksGame : ConsoleGame<TanksGame>
{
    #region Constructors
    public TanksGame() : base("Tanks")
    {
        IterationSleep = 200;
        GameObjects.Add(new Tank(new Point(Current.WindowWidth / 2 - 8 / 2, Current.WindowHeight - Tank.TankHeight - 1)));
        GameObjects.Add(new Plane());
        ConsolePrimitives.DrawHorizontalLine(Current.WindowHeight - 1, 0, Current.WindowWidth - 1, '~', ConsoleColor.Green);
    }
    #endregion
}