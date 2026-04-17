using LvivPK01GameEngine;

namespace AsteroidDodge;

public class AsteroidGenerator : GameObject
{
    #region Overrides
    public override void Update()
    {
        if (Random.Shared.NextDouble() < AsteroidDodgeGame.Current!.Score.Iteration / 500.0)
        {
            var location = new Point(AsteroidDodgeGame.Current.WindowWidth - 3, Random.Shared.Next(AsteroidDodgeGame.Current.WindowHeight));

            AsteroidDodgeGame.Current.GameObjects.Add(new Asteroid(location));
        }
    }
    #endregion
}