using LvivPK01GameEngine;

namespace Robotron2084
{
    public class ScoreKeeper : TangibleGameObject
    {
        #region Overrides
        public override void Update()
        {
            //Do nothing
        }

        public override void Draw()
        {
            Point.Zero.SetCursorPosition();
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.BackgroundColor = ConsoleColor.Black;
            Console.Write($"Enemies Killed: {KilledEnemiesCount}");
        }

        public override void Erase()
        {
            //Do nothing
        }
        #endregion

        #region Properties
        public int KilledEnemiesCount { get; set; }
        #endregion
    }
}
