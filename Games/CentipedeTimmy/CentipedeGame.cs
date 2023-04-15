using LvivPK01GameEngine;

namespace CentipedeTimmy
{
    public class CentipedeGame : Game
    {
        #region Constructors
        public CentipedeGame()
        {
            var mashroom = new Mushroom(new Point(10, 10));
            GameObjects.Add(mashroom);
        }
        #endregion

        #region Properties
        public override string Name => "Centipede Timmy";
        #endregion
    }
}
