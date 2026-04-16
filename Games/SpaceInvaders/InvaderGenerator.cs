using LvivPK01GameEngine;

namespace SpaceInvaders
{
    public class InvaderGenerator : GameObject
    {
        #region Overrides
        public override void Update()
        {
            if (ConsoleGame.Rnd.NextDouble() < 0.05)
            {
                SpaceInvadersGame.Current!.GameObjects.Add(new Invader(new Point(ConsoleGame.Rnd.Next(Console.WindowWidth - 1), 0)));
            }
        }
        #endregion
    }
}
