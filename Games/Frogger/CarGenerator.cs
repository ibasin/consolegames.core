using LvivPK01GameEngine;

namespace FredFrogger
{
    public class CarGenerator : GameObject
    {
        #region Overrides
        public override void Update()
        {
            if (ConsoleGame.Rnd.NextDouble() < FredFroggerGame.Current!.Score.Iteration/500.00)
            {
                var location = new Point(Console.WindowWidth - 14, ConsoleGame.Rnd.Next(Console.WindowHeight));
                FredFroggerGame.Current.GameObjects.Add(new Car(location));
            }
        }
        #endregion
    }
}
