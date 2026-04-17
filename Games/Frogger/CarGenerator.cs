using LvivPK01GameEngine;

namespace FredFrogger;

public class CarGenerator : GameObject
{
    #region Overrides
    public override void Update()
    {
        if (Random.Shared.NextDouble() < FredFroggerGame.Current!.Score.Iteration/500.00)
        {
            var location = new Point(FredFroggerGame.Current.WindowWidth - 14, Random.Shared.Next(FredFroggerGame.Current.WindowHeight));
            FredFroggerGame.Current.GameObjects.Add(new Car(location));
        }
    }
    #endregion
}