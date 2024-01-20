using LvivPK01GameEngine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gun_Fight
{
    public class CactusGenerator : GameObject
    {
        public override void Update()
        {
            if (Game.Rnd.Next(75) == 0)
            {
                var count = 20;
                while (count-- >= 0)
                {
                    var cactus = Cactus.CreateRandom();
                    if (!GunFightGame.Current!.IsCollidingWithOtherCactus(cactus))
                    {
                        GunFightGame.Current!.GameObjects.Add(cactus);
                        break;
                    }
                }
            }
            
        }
    }
}
