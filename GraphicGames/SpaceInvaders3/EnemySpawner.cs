using LvivPK01GameEngine;

namespace SpaceInvaders3;

public class EnemySpawner : GameObject
{
    #region Overrides
    public override void Update()
    {
        if (EnemiesCount < 5 && Random.Shared.Next(20000) <= 2 || EnemiesCount == 0)
        {
            var enemyShip = new EnemyShip(Point.Zero);
            var randomX = Random.Shared.Next(SpaceInvadersGame.Current.WindowWidth - enemyShip.Body.Size.X);
            enemyShip.Location = new Point(randomX, 3);
            SpaceInvadersGame.Current.GameObjects.Add(enemyShip);
            EnemiesCount++;
        }
    }
    #endregion

    #region Properties
    public static int EnemiesCount { get; set; }
    #endregion
}