using LvivPK01GameEngine;

namespace FlappyBird
{
    public class BarrierGenerator : GameObject
    {
        #region Overrides
        public override void Update()
        {
            CoolDown--;
            if (CoolDown <= 0) 
            {
                FlappyBirdGame.Current!.GameObjects.Add(new Barrier());

                CoolDown = 25;
            }
        }
        #endregion

        #region Properties
        protected int CoolDown { get; set; }
        #endregion
    }
}
