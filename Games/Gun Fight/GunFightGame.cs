using LvivPK01GameEngine;

namespace Gun_Fight
{
    public class GunFightGame : Game
    {
        public GunFightGame() 
        {
            Current = this;

            IterationSleep = 10;
            
            //set up left player
            var x = Console.WindowWidth / 3 - 35;
            var y = Console.WindowHeight - 18;
            LeftPlayer = new LeftPlayer(new Point(x, y));
            GameObjects.Add(LeftPlayer);

            //set up right player
            var a = Console.WindowWidth - 9;
            var b = Console.WindowHeight - 18;
            RightPlayer = new RightPlayer(new Point(a, b));
            GameObjects.Add(RightPlayer);

            //set up cacti
            for (var i = 0; i < 11; i++)
            {
                var cactus = Cactus.CreateRandom();
                if (IsCollidingWithOtherCactus(cactus))
                {
                    i--;
                    continue;
                }

                GameObjects.Add(cactus);
            }

            GameObjects.Add(new CactusGenerator());
        }

        #region Methods
        public bool IsCollidingWithOtherCactus(Cactus cactus)
        {
            foreach (var gameObject in GameObjects)
            {
                if (gameObject is Cactus)
                {
                    var otherCactus = (Cactus)gameObject;
                    if (cactus.Body.IsCollidingAtLocation(cactus.Location, otherCactus.Body, otherCactus.Location)) return true;
                }
            }
            return false;
        }
        #endregion

        #region Properties
        public override string Name => "Gun Fight";

        public static GunFightGame? Current { get; private set; }
        public LeftPlayer LeftPlayer { get; private set; }
        public RightPlayer RightPlayer { get; private set;}
        #endregion

    }
}