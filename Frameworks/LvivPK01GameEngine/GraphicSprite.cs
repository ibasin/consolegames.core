using System.Numerics;
using Raylib_cs;

namespace LvivPK01GameEngine;

public class GraphicSprite
{
    #region Constructors
    public GraphicSprite(Texture2D texture, float scale = 1.0f)
    {
        Texture = texture;
        Scale = scale;
    }
    #endregion
    
    #region Methods
    public virtual bool Draw(Vector2 location)
    {
        return Draw(new Point(location));
    }
    public virtual bool Draw(Point location)
    {
        var result = IsFullyValidAtLocation(location);
        Raylib.DrawTextureEx(Texture, location.ToVector2(), Rotation, Scale, TintColor);
        return result;
    }

    public virtual bool Erase(Vector2 location, Color bgColor)
    {
        return Erase(new Point(location), bgColor);
    }
    public virtual bool Erase(Point location, Color bgColor)
    {
        var result = IsFullyValidAtLocation(location);
        Raylib.DrawRectangle(location.X, location.Y, Size.X, Size.Y, bgColor);
        return result;
    }

    public virtual bool IsFullyValidAtLocation(Vector2 location)
    {
        return IsFullyValidAtLocation(location.ToPoint());
    }
    public virtual bool IsFullyValidAtLocation(Point location)
    {
        // ReSharper disable once ReplaceWithSingleAssignment.True
        var result = true;

        if (location.X < 0) result = false;
        if (location.X + Size.X > Game.CurrentInternal.WindowWidth) result = false;

        if (location.Y < 0) result = false;
        if (location.Y + Size.Y > Game.CurrentInternal.WindowHeight) result = false;

        return result;
    }

    public virtual bool IsCollidingAtLocation(Vector2 myLocation, Vector2 point)
    {
        return IsCollidingAtLocation(myLocation.ToPoint(), point.ToPoint());
    }
    public virtual bool IsCollidingAtLocation(Point myLocation, Point point)
    {
        // ReSharper disable once ReplaceWithSingleAssignment.True
        var result = true;

        if (myLocation.X <= point.X) result = false;
        if (myLocation.X + Size.X >= point.X) result = false;

        if (myLocation.Y <= point.Y) result = false;
        if (myLocation.Y + Size.X >= point.Y) result = false;

        return result;
    }

    public virtual bool IsCollidingAtLocation(Vector2 myLocation, GraphicSprite otherSprite, Vector2 otherSpriteLocation)
    {
        return IsCollidingAtLocation(myLocation.ToPoint(), otherSprite, otherSpriteLocation.ToPoint());
    }
    public virtual bool IsCollidingAtLocation(Point myLocation, GraphicSprite otherSprite, Point otherSpriteLocation)
    {
        // ReSharper disable once ReplaceWithSingleAssignment.True
        var result = true;

        if (myLocation.X > otherSpriteLocation.X + otherSprite.Size.X) result = false;
        if (otherSpriteLocation.X > myLocation.X + Size.X) result = false;

        if (myLocation.Y > otherSpriteLocation.Y + otherSprite.Size.Y) result = false;
        if (otherSpriteLocation.Y > myLocation.Y + Size.Y) result = false;

        return result;
    }

    public virtual Point Size => new((int)(Texture.Width * Scale), (int)(Texture.Height * Scale));
    #endregion

    #region Properties
    public Texture2D Texture { get; set; }
    public float Scale { get; set; }
    public Color TintColor { get; set; } = Color.White;
    public float Rotation { get; set; } = 0;
    #endregion
}