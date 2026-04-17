using LvivPK01GameEngine;

namespace FredFrogger;

public class FredFroggerGame : ConsoleGame<FredFroggerGame>
{
    #region Constructors
    public FredFroggerGame() : base("Frogger")
    {
        IterationSleep = 200;

        //setupFrog
        var x = Current.WindowWidth / 4 - 1;
        var y = Current.WindowHeight / 3;
        Frog = new Frog(new Point(x, y));
        GameObjects.Add(Frog);

        //addCar
        GameObjects.Add(new Car(new Point(Current.WindowWidth / 2 - 8 / 2, Current.WindowHeight - Car.CarHeight - 1)));
        CarGenerator = new CarGenerator();
        GameObjects.Add(CarGenerator);

        Score = new Score();
        GameObjects.Add(Score);
    }
    #endregion

    #region Properties
    public Frog Frog { get; private set; }
    public int CarCount { get; set; }
    public Score Score { get; }
    public CarGenerator CarGenerator { get; set; }
    #endregion
}