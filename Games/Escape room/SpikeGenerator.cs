using LvivPK01GameEngine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Escape_room
{
    internal class SpikeGenerator : GameObject
    {
        public override void Update()
        {
            if (Rnd.NextDouble() < .02)
            {
                EscapeRoomGame.Current.GameObjects.Add(new Spike(4, Console.WindowWidth - 1));
            }
        }

        protected Random Rnd { get; set; } = new Random();
    }
}
