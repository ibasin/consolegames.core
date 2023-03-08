using LvivPK01GameEngine;

namespace AsteroidDodge
{
    public class AsteroidDodgeGame : Game
    {
        #region Constructors
        public AsteroidDodgeGame()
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

        #region Overrides
        public override string Name => "Asteroid Dodge";
        #endregion

        #region Properties
        public static AsteroidDodgeGame? Current { get; private set; }
        public Ship Ship { get; }
        public AsteroidGenerator AsteroidGenerator { get; }
        public Score Score { get; }
        #endregion
    }
}