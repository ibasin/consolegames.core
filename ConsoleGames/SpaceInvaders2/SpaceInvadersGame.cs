using LvivPK01GameEngine;

namespace SpaceInvaders2;

public class SpaceInvadersGame : ConsoleGame<SpaceInvadersGame>
{
    #region Constructors
    public SpaceInvadersGame() : base("Space Invaders 2")
    {
        Console.OutputEncoding = System.Text.Encoding.Unicode;

        var playerShip = new PlayerShip(Point.Zero);
        playerShip.Location = new Point(Current.WindowWidth / 2 - playerShip.Body.Size.X / 2, Current.WindowHeight - playerShip.Body.Size.Y - 2);
        GameObjects.Add(playerShip);

        var enemySpawner = new EnemySpawner();
        GameObjects.Add(enemySpawner);

        var scoreKeeper = new ScoreKeeper();
        GameObjects.Add(scoreKeeper);

        //IterationSleep = 250;
    }
    #endregion
}
