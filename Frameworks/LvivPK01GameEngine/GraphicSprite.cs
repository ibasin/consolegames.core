using Raylib_cs;

namespace LvivPK01GameEngine;

public class GraphicSprite
{
    #region Constructors
    public GraphicSprite(Texture2D texture)
    {
        Texture = texture;
    }
    #endregion
    
    #region Methods
    public bool Draw(Point location)
    {
        var result = IsFullyValidAtLocation(location);
        Raylib.DrawTexture(Texture, location.X, location.Y, Color.White);
        return result;
    }
    public bool Erase(Point location, Color bgColor)
    {
        var result = IsFullyValidAtLocation(location);
        Raylib.DrawRectangle(location.X, location.Y, Texture.Width, Texture.Height, bgColor);
        return result;
    }
    public bool IsFullyValidAtLocation(Point location)
    {
        // ReSharper disable once ReplaceWithSingleAssignment.True
        var result = true;

        if (location.X < 0) result = false;
        if (location.X + Texture.Width > Game.CurrentInternal.WindowWidth) result = false;

        if (location.Y < 0) result = false;
        if (location.Y + Texture.Height > Game.CurrentInternal.WindowHeight) result = false;

        return result;
    }
    public bool IsCollidingAtLocation(Point myLocation, Point point)
    {
        // ReSharper disable once ReplaceWithSingleAssignment.True
        var result = true;

        if (myLocation.X <= point.X) result = false;
        if (myLocation.X + Texture.Width >= point.X) result = false;

        if (myLocation.Y <= point.Y) result = false;
        if (myLocation.Y + Texture.Width >= point.Y) result = false;

        return result;
    }
    public bool IsCollidingAtLocation(Point myLocation, GraphicSprite otherSprite, Point otherSpriteLocation)
    {
        // ReSharper disable once ReplaceWithSingleAssignment.True
        var result = true;

        if (myLocation.X > otherSpriteLocation.X + otherSprite.Size.X) result = false;
        if (otherSpriteLocation.X > myLocation.X + Size.X) result = false;

        if (myLocation.Y > otherSpriteLocation.Y + otherSprite.Size.Y) result = false;
        if (otherSpriteLocation.Y > myLocation.Y + Size.Y) result = false;

        return result;
    }

    public Point Size => new(Texture.Width, Texture.Height);
    #endregion

    #region Properties
    public Texture2D Texture { get; }
    #endregion
}