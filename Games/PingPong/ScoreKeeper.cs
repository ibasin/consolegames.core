using LvivPK01GameEngine;

namespace PingPong
{
    public class ScoreKeeper : GameObject
    {
        #region Overrides
        public override void Update()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.BackgroundColor = ConsoleColor.Black;
            var scoreStr = $"{PingPongGame.LeftScore}:{PingPongGame.RightScore}";
            Console.SetCursorPosition((Console.WindowWidth - scoreStr.Length)/2, 0);
            Console.Write(scoreStr);
        }
        #endregion
    }
}
