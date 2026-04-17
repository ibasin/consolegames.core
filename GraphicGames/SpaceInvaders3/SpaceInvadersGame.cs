using System.Numerics;
using LvivPK01GameEngine;
using Raylib_cs;

namespace SpaceInvaders3;

public class SpaceInvadersGame : GraphicGame<SpaceInvadersGame>
{
    #region Constructors
    public SpaceInvadersGame() : base("Space Invaders3", 1800, 1200, Color.Black)
    {
        //draw background
        Raylib.BeginDrawing();
        var texture = Raylib.LoadTexture("splash.png");
        var hScale = (float)Current.WindowWidth / texture.Width;
        Raylib.DrawTextureEx(texture, new Vector2(0, 0), 0, hScale, Color.White);
        Raylib.EndDrawing();

        //wait 2.5 seconds
        Thread.Sleep(2500);
        
        var playerShip = new PlayerShip(Point.Zero);
        playerShip.Location = new Point(Point.WindowCenter.X - playerShip.Body.Size.X / 2, SpaceInvadersGame.Current.WindowHeight - playerShip.Body.Size.Y - 40);
        GameObjects.Add(playerShip);

        var enemySpawner = new EnemySpawner();
        GameObjects.Add(enemySpawner);

        var scoreKeeper = new ScoreKeeper();
        GameObjects.Add(scoreKeeper);
    }
    #endregion
}