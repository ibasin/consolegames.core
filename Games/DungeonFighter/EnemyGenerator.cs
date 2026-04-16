using LvivPK01GameEngine;

namespace DungeonFighter
{
    public class EnemyGenerator : GameObject
    {
        public override void Update()
        {
            if (ConsoleGame.Rnd.NextDouble() < 0.03 && DungeonFighterGame.Current!.Enemies.Count < 25)
            {
                var enemySpawnLocationDefiner = ConsoleGame.Rnd.Next(0, 4);
                const int range = 6;
                if (enemySpawnLocationDefiner == 0)
                {
                    //top of the screen
                    DungeonFighterGame.Current.GameObjects.Add(new EnemyType1(new Point(Console.WindowWidth/2 - range/2 + ConsoleGame.Rnd.Next(range) , 0)));
                }
                else if (enemySpawnLocationDefiner == 1)
                {
                    //bottom of the screen
                    DungeonFighterGame.Current.GameObjects.Add(new EnemyType1(new Point(Console.WindowWidth / 2 - range / 2 + ConsoleGame.Rnd.Next(range), Console.WindowHeight - 1)));
                }
                else if (enemySpawnLocationDefiner == 2)
                {
                    //right of the screen
                    DungeonFighterGame.Current.GameObjects.Add(new EnemyType1(new Point(Console.WindowWidth - 1, Console.WindowHeight / 2 - range / 2 + ConsoleGame.Rnd.Next(range))));
                }
                else if (enemySpawnLocationDefiner == 3)
                {
                    //left of the screen
                    DungeonFighterGame.Current.GameObjects.Add(new EnemyType1(new Point(0, Console.WindowHeight / 2 - range / 2 + ConsoleGame.Rnd.Next(range))));
                }
            }
        }
    }
}
