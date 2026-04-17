using LvivPK01GameEngine;

namespace Asteroids;

public class AsteroidGame : ConsoleGame<AsteroidGame>
{
    #region Constructor
    public AsteroidGame() : base("Asteroids")
    {
        Ship = new Ship(new Point(25,25));
        GameObjects.Add(Ship);

        GameObjects.Add(new AsteroidGenerator());

        Score = new Score();
        GameObjects.Add(Score);
    }
    #endregion

    #region Properties
    public Ship Ship { get; }
    public Score Score { get; set; }
    #endregion
}