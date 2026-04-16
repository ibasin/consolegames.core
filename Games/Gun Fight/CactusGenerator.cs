using LvivPK01GameEngine;

namespace Gun_Fight
{
    public class CactusGenerator : GameObject
    {
        public override void Update()
        {
            if (ConsoleGame.Rnd.Next(75) == 0)
            {
                var count = 20;
                while (count-- >= 0)
                {
                    var cactus = Cactus.CreateRandom();
                    if (!GunFightGame.Current!.IsCollidingWithOtherCactus(cactus))
                    {
                        GunFightGame.Current.GameObjects.Add(cactus);
                        break;
                    }
                }
            }
            
        }
    }
}
