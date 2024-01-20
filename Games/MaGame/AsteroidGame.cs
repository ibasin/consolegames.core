using Asteroids;
using LvivPK01GameEngine;

namespace Asteroids
{
    public class AsteroidGame : Game
    {
        #region Constructor
        public AsteroidGame() 
        {
            Ship = new Ship(new Point(25,25));
            GameObjects.Add(Ship);

            GameObjects.Add(new AsteroidGenerator());

            Score = new Score();
            GameObjects.Add(Score);
         
            Current = this;
        }
        #endregion

        #region Properties
        public override string Name => "Asteroids";

        public static AsteroidGame? Current { get; private set; }
        public Ship Ship { get; }
        public Score Score { get; set; }
        #endregion
    }
}
