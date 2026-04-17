using LvivPK01GameEngine;

namespace SpaceInvaders3;

public class SpaceInvadersGame : GraphicGame<SpaceInvadersGame>
{
    #region Constructors
    public SpaceInvadersGame() : base("Space Invaders3", 800, 600)
    {
        //var playerShip = new PlayerShip(Point.Zero);
        //playerShip.Location = new Point(Console.WindowWidth / 2 - playerShip.Body.Size.X / 2, Console.WindowHeight - playerShip.Body.Size.Y - 2);
        //GameObjects.Add(playerShip);

        //var enemySpawner = new EnemySpawner();
        //GameObjects.Add(enemySpawner);

        //var scoreKeeper = new ScoreKeeper();
        //GameObjects.Add(scoreKeeper);

        //IterationSleep = 250;
    }
    #endregion
}