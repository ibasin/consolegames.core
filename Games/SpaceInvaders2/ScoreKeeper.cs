using LvivPK01GameEngine;

namespace SpaceInvaders2;

public class ScoreKeeper : GameObject
{
    #region Overrides
    public override void Update()
    {
        Point.Zero.SetCursorPosition();
        Console.BackgroundColor = ConsoleColor.Black;
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.Write($"Score: {DeadEnemiesCount}");
    }
    #endregion

    #region Properties
    public static int DeadEnemiesCount { get; set; }
    #endregion
}