using LvivPK01GameEngine;
using Raylib_cs;

namespace SpaceInvaders3;

public class SpaceInvadersGame : GraphicGame<SpaceInvadersGame>
{
    #region Constructors
    public SpaceInvadersGame() : base("Space Invaders3", 800, 600, Color.Black)
    {
        var playerShip = new PlayerShip(Point.Zero);
        playerShip.Location = Point.WindowCenter.Move(Go.Left, playerShip.Body.Size.X / 2).Move(Go.Up, playerShip.Body.Size.Y - 2);
        //GameObjects.Add(playerShip);

        //var enemySpawner = new EnemySpawner();
        //GameObjects.Add(enemySpawner);

        //var scoreKeeper = new ScoreKeeper();
        //GameObjects.Add(scoreKeeper);

        //IterationSleep = 250;
    }
    #endregion
}