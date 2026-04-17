using LvivPK01GameEngine;

namespace AsteroidDodge;

public class AsteroidDodgeGame : ConsoleGame<AsteroidDodgeGame>
{
    #region Constructors
    public AsteroidDodgeGame() : base("Asteroid Dodge")
    {
        Ship = new Ship(new Point(Current.WindowWidth / 19 - 16 / 4, Current.WindowHeight - 13));
        GameObjects.Add(Ship);

        AsteroidGenerator = new AsteroidGenerator();
        GameObjects.Add(AsteroidGenerator);

        Score = new Score();
        GameObjects.Add(Score);
    }
    #endregion

    #region Properties
    public Ship Ship { get; }
    public AsteroidGenerator AsteroidGenerator { get; }
    public Score Score { get; }
    #endregion
}