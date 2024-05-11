using LvivPK01GameEngine;

namespace Escape_room
{
    internal class SpikeGenerator : GameObject
    {
        public override void Update()
        {
            if (Rnd.NextDouble() < .02)
            {
                EscapeRoomGame.Current!.GameObjects.Add(new Spike(4, Console.WindowWidth - 1));
            }
        }

        protected Random Rnd { get; set; } = new Random();
    }
}
