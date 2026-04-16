using LvivPK01GameEngine;

namespace AsteroidDodge
{
    public class AsteroidDodgeGame : ConsoleGame
    {
        #region Constructors
        public AsteroidDodgeGame() : base("Asteroid Dodge")
        {
            Ship = new Ship(new Point(Console.WindowWidth / 19 - 16 / 4, Console.WindowHeight - 13));
            GameObjects.Add(Ship);

            AsteroidGenerator = new AsteroidGenerator();
            GameObjects.Add(AsteroidGenerator);
            Current = this;

            Score = new Score();
            GameObjects.Add(Score);
        }
        #endregion

        #region Properties
        public static AsteroidDodgeGame? Current { get; private set; }
        public Ship Ship { get; }
        public AsteroidGenerator AsteroidGenerator { get; }
        public Score Score { get; }
        #endregion
    }
}