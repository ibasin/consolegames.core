using LvivPK01GameEngine;
using Raylib_cs;

namespace SpaceInvaders3;

public class SpaceInvadersGame : GraphicGame<SpaceInvadersGame>
{
    #region Constructors
    public SpaceInvadersGame() : base("Space Invaders3", 1800, 1200, Color.Black)
    {
        Current.PlaySound("Resources/launch-sequence.mp3");
        Current.ShowSplashScreen("Resources/splash.png", 3000);
        
        var playerShip = new PlayerShip(Point.Zero);
        playerShip.Location = new Point(Point.WindowCenter.X - playerShip.Body.Size.X / 2, SpaceInvadersGame.Current.WindowHeight - playerShip.Body.Size.Y - 40);
        GameObjects.Add(playerShip);

        var enemySpawner = new EnemySpawner();
        GameObjects.Add(enemySpawner);

        var scoreKeeper = new ScoreKeeper();
        GameObjects.Add(scoreKeeper);
    }
    #endregion

    #region Properties
    public Sound? MissileLaunch { get; set; }
    public Sound? Explosion { get; set; }
    #endregion
}