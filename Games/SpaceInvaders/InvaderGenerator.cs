using LvivPK01GameEngine;

namespace SpaceInvaders;

public class InvaderGenerator : GameObject
{
    #region Overrides
    public override void Update()
    {
        if (Random.Shared.NextDouble() < 0.05)
        {
            SpaceInvadersGame.Current!.GameObjects.Add(new Invader(new Point(Random.Shared.Next(SpaceInvadersGame.Current.WindowWidth - 1), 0)));
        }
    }
    #endregion
}