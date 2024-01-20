using LvivPK01GameEngine;

namespace FlappyBird
{
    public class Score : TangibleGameObject
    {
        #region Overrides
        public override void Erase()
        {
        }

        public override void Update()
        {
            Iteration++;
        }

        public override void Draw()
        {
            Point.Zero.SetCursorPosition();
            Console.ForegroundColor = ConsoleColor.White;
            Console.BackgroundColor = ConsoleColor.Black;
            Console.Write($"Score: {Iteration}");
        }
        #endregion

        #region Properties
        public int Iteration { get; set; }
        #endregion
    }
}

