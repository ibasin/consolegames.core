using LvivPK01GameEngine;

namespace SpaceInvaders
{
    public class SpaceInvadersGame : ConsoleGame
    {
        #region Constructors
        public SpaceInvadersGame() : base("Space Invaders")
        {
            Current = this;
            GameObjects.Add(new ScoreKeeper());
            GameObjects.Add(new InvaderGenerator());
            GameObjects.Add(new SpaceShip(new Point(Console.WindowWidth / 2, Console.WindowHeight - 2)));
        }
        #endregion

        #region Properties
        public static SpaceInvadersGame? Current { get; protected set; }
        public static int InvadersKilled { get; set; }
        #endregion
    }
}
