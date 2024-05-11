using LvivPK01GameEngine;

namespace _TRONOAH_
{
    public class TronoahGame : Game
    {
        #region Constructors
        public TronoahGame()
        {
            Player1 = new LightCycle(ConsoleKey.UpArrow, ConsoleKey.DownArrow, ConsoleKey.LeftArrow, ConsoleKey.RightArrow, new Point(110, 12), DirectionEnum.Left, ConsoleColor.Blue);
            Player2 = new LightCycle(ConsoleKey.W, ConsoleKey.S, ConsoleKey.A, ConsoleKey.D, new Point(10, 12), DirectionEnum.Right, ConsoleColor.Red);
            GameObjects.Add(Player1);
            GameObjects.Add(Player2);
            Current = this;
        }
        #endregion

        #region Properties
        public static TronoahGame? Current { get; protected set; }
        public override string Name => "TRONOAH";

        public LightCycle Player1 { get; }
        public LightCycle Player2 { get; }
        #endregion
    }
}
