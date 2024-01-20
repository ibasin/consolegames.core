using LvivPK01GameEngine;

namespace DungeonFighter
{
    public class DungeonFighterGame : Game
    {
        #region Constructors
        public DungeonFighterGame()
        {
            Current = this;
            IterationSleep = 15;
            Player = new Player(new Point(Console.WindowWidth/2, Console.WindowHeight/2));
            GameObjects.Add(Player);
            GameObjects.Add(new EnemyGenerator());
        }
        #endregion
        #region Properties
        public static DungeonFighterGame? Current { get; private set; }
        public override string Name => "Dungeon Fighter";
        public Player Player { get; set; }
        public List<EnemyType1> Enemies { get; } = new List<EnemyType1>();
        public int EnemiesKilled { get; set; } = 0;
        #endregion
    
    }   
}
