using LvivPK01GameEngine;

namespace AsteroidDodge
{
    public class AsteroidGenerator : GameObject
    {
        #region Overrides
        public override void Update()
        {
            if (ConsoleGame.Rnd.NextDouble() < AsteroidDodgeGame.Current!.Score.Iteration / 500.0)
            {
                var location = new Point(Console.WindowWidth - 3, ConsoleGame.Rnd.Next(Console.WindowHeight));

                AsteroidDodgeGame.Current.GameObjects.Add(new Asteroid(location));
            }
        }
        #endregion
    }
}