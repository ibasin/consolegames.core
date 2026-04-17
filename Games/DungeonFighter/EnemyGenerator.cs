using LvivPK01GameEngine;

namespace DungeonFighter;

public class EnemyGenerator : GameObject
{
    public override void Update()
    {
        if (Random.Shared.NextDouble() < 0.03 && DungeonFighterGame.Current!.Enemies.Count < 25)
        {
            var enemySpawnLocationDefiner = Random.Shared.Next(0, 4);
            const int range = 6;
            if (enemySpawnLocationDefiner == 0)
            {
                //top of the screen
                DungeonFighterGame.Current.GameObjects.Add(new EnemyType1(new Point(DungeonFighterGame.Current.WindowWidth/2 - range/2 + Random.Shared.Next(range) , 0)));
            }
            else if (enemySpawnLocationDefiner == 1)
            {
                //bottom of the screen
                DungeonFighterGame.Current.GameObjects.Add(new EnemyType1(new Point(DungeonFighterGame.Current.WindowWidth / 2 - range / 2 + Random.Shared.Next(range), DungeonFighterGame.Current.WindowHeight - 1)));
            }
            else if (enemySpawnLocationDefiner == 2)
            {
                //right of the screen
                DungeonFighterGame.Current.GameObjects.Add(new EnemyType1(new Point(DungeonFighterGame.Current.WindowWidth - 1, DungeonFighterGame.Current.WindowHeight / 2 - range / 2 + Random.Shared.Next(range))));
            }
            else if (enemySpawnLocationDefiner == 3)
            {
                //left of the screen
                DungeonFighterGame.Current.GameObjects.Add(new EnemyType1(new Point(0, DungeonFighterGame.Current.WindowHeight / 2 - range / 2 + Random.Shared.Next(range))));
            }
        }
    }
}