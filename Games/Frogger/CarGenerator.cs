using LvivPK01GameEngine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FredFrogger
{
    public class CarGenerator : GameObject
    {
        #region Overrides
        public override void Update()
        {
            if (Game.Rnd.NextDouble() < FredFroggerGame.Current!.Score.Iteration/500.00)
            {
                var location = new Point(Console.WindowWidth - 3, Game.Rnd.Next(Console.WindowHeight));
                FredFroggerGame.Current.GameObjects.Add(new Car(location));
            }
        }
        #endregion
    }
}
