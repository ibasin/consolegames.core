using LvivPK01GameEngine;
using Raylib_cs;

namespace SpaceInvaders3;

public class Explosion : TangibleGameObject
{
    #region Constructors
    public Explosion(Point location)
    {
        Location = location;

        Texture2D[] frames =
        [
            Raylib.LoadTexture("Resources/explosion1.png"),
            Raylib.LoadTexture("Resources/explosion2.png"),
            Raylib.LoadTexture("Resources/explosion3.png"),
            Raylib.LoadTexture("Resources/explosion4.png")
        ];
        Body = new GraphicAnimatedSprite(frames, 1.2f);

        IterationsPerFrame = 100;
    }
    #endregion

    #region Overrides
    public override void Update()
    {
        IterationCount++;
        if (IterationCount >= IterationsPerFrame * Body.Frames.Length) ToDelete = true;
    }
    public override void Draw()
    {
        Body.Draw(Location, Math.Min(IterationCount / IterationsPerFrame, Body.Frames.Length - 1));
    }
    public override void Erase()
    {
        Body.Erase(Location, Color.Black);
    }
    #endregion

    #region Propeties
    public Point Location { get; set; }
    public GraphicAnimatedSprite Body { get; }

    public int IterationsPerFrame { get; set; }
    public int IterationCount { get; set; }
    #endregion
}