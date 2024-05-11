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
            
            int currentLevel = RobotronGame.Current!.CurrentLevel;

            Point.Zero.SetCursorPosition();
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.BackgroundColor = ConsoleColor.Black;
            Console.Write($"Level: {currentLevel+1}   Score: {Score}");
        }

        public override void Erase()
        {
            //Do nothing
        }
        #endregion

        #region Properties
        public int Score { get; set; }
        #endregion
    }
}
