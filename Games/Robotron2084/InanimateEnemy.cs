using LvivPK01GameEngine;

namespace Robotron2084
{
    public abstract class InanimateEnemy : TangibleGameObject 
    {
        public override void Erase()
        {
            //do nothing, don't erase in normal game loop because drawn once at the beginnnig of each level
        }
        public abstract void InternalErase(); //this is to erase enemy if shot by player
    }
}
