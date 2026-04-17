using LvivPK01GameEngine;

namespace DungeonFighter;

public class DungeonFighterGame : ConsoleGame<DungeonFighterGame>
{
    #region Constructors
    public DungeonFighterGame() : base("Dungeon Fighter")
    {
        IterationSleep = 15;
        Player = new Player(new Point(Current.WindowWidth/2, Current.WindowHeight/2));
        GameObjects.Add(Player);
        GameObjects.Add(new EnemyGenerator());
    }
    #endregion

    #region Properties
    public Player Player { get; set; }
    public List<EnemyType1> Enemies { get; } = new();
    public int EnemiesKilled { get; set; } = 0;
    #endregion
    
}