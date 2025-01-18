using LvivPK01GameEngine;

namespace SpaceInvaders2;

public class SpaceInvadersGame : Game
{
    #region Constructors
    public SpaceInvadersGame()
    {
        Console.OutputEncoding = System.Text.Encoding.Unicode;

        var playerShip = new PlayerShip(Point.Zero);
        playerShip.Location = new Point(Console.WindowWidth / 2 - playerShip.Body.Size.X / 2, Console.WindowHeight - playerShip.Body.Size.Y - 2); 

        GameObjects.Add(playerShip);
    }
    #endregion

    #region Overrides
    public override string Name => "Space Invaders 2";
    #endregion
}
