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

        Player = new PlayerShip(Point.Zero);
        Player.Location = new Point(Point.WindowCenter.X - Player.Body.Size.X / 2, SpaceInvadersGame.Current.WindowHeight - Player.Body.Size.Y - 40);
        GameObjects.Add(Player);

        var enemySpawner = new EnemySpawner();
        GameObjects.Add(enemySpawner);

        var scoreKeeper = new ScoreKeeper();
        GameObjects.Add(scoreKeeper);
    }
    #endregion

    #region Properties
    public PlayerShip Player { get; }

    public Sound? MissileLaunch { get; set; }
    public Sound? Explosion { get; set; }
    #endregion
}