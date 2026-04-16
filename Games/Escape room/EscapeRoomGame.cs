using LvivPK01GameEngine;

namespace Escape_room
{
    public class EscapeRoomGame : ConsoleGame
    {
        #region Constructors
        public EscapeRoomGame() : base("Escape Room")
        {
            Current = this;
            IterationSleep = 30;

            Escapest = new Escapest();

            GameObjects.Add(Escapest);
            GameObjects.Add(new SpikeGenerator());
        }
        #endregion

        #region Properties
        public Escapest Escapest { get; }
        public static EscapeRoomGame? Current { get; protected set; }
        //public Point Location { get; set; }
        #endregion
    }

}
