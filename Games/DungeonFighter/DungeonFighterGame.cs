using LvivPK01GameEngine;

namespace DungeonFighter
{
    public class DungeonFighterGame : ConsoleGame
    {
        #region Constructors
        public DungeonFighterGame() : base("Dungeon Fighter")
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
        public Player Player { get; set; }
        public List<EnemyType1> Enemies { get; } = new List<EnemyType1>();
        public int EnemiesKilled { get; set; } = 0;
        #endregion
    
    }   
}
