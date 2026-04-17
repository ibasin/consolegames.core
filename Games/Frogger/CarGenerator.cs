using LvivPK01GameEngine;

namespace FredFrogger;

public class CarGenerator : GameObject
{
    #region Overrides
    public override void Update()
    {
        if (Game.Rnd.NextDouble() < FredFroggerGame.Current!.Score.Iteration/500.00)
        {
            var location = new Point(FredFroggerGame.Current.WindowWidth - 14, Game.Rnd.Next(FredFroggerGame.Current.WindowHeight));
            FredFroggerGame.Current.GameObjects.Add(new Car(location));
        }
    }
    #endregion
}