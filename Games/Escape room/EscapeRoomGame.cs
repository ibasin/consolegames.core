using Escape;
using LvivPK01GameEngine;
using System.Transactions;

namespace Escape_room
{
    public class EscapeRoomGame : Game
    {
        #region Constructors
        public EscapeRoomGame()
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
        public override string Name => "Escape Room Game";
        //public Point Location { get; set; }
        #endregion
    }

}
