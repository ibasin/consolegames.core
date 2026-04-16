using LvivPK01GameEngine;

namespace Asteroids
{
    public class AsteroidGenerator : GameObject
    {
        public override void Update()
        {
            if (ConsoleGame.Rnd.NextDouble() < 1.0/20.0)
            {
                AsteroidGame.Current!.GameObjects.Add(Asteroid.CreateAtRandomLocation());
            }
        }
    }
}
