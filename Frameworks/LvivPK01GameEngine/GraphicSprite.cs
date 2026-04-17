using Raylib_cs;

namespace LvivPK01GameEngine;

public class GraphicSprite
{
    #region Constructors
    // ReSharper disable once IntroduceOptionalParameters.Global
    public GraphicSprite(Texture2D texture, Color tintColor) : this(texture, tintColor, 1.0f) { }
    public GraphicSprite(Texture2D texture, float scale) : this(texture, Color.White, scale) { }
    public GraphicSprite(Texture2D texture, Color tintColor, float scale)
    {
        Texture = texture;
        Scale = scale;
        TinColor = tintColor;
    }
    #endregion
    
    #region Methods
    public virtual bool Draw(Point location)
    {
        var result = IsFullyValidAtLocation(location);
        
        Raylib.BeginDrawing();
        Raylib.DrawTextureEx(Texture, location.ToVector2(), 0, Scale, Color.White);
        Raylib.EndDrawing();
        
        return result;
    }
    public virtual bool Erase(Point location, Color bgColor)
    {
        var result = IsFullyValidAtLocation(location);

        Raylib.BeginDrawing();
        Raylib.DrawRectangle(location.X, location.Y, Size.X, Size.Y, bgColor);
        Raylib.EndDrawing();

        return result;
    }
    public virtual bool IsFullyValidAtLocation(Point location)
    {
        // ReSharper disable once ReplaceWithSingleAssignment.True
        var result = true;

        if (location.X < 0) result = false;
        if (location.X + Texture.Width > Game.CurrentInternal.WindowWidth) result = false;

        if (location.Y < 0) result = false;
        if (location.Y + Texture.Height > Game.CurrentInternal.WindowHeight) result = false;

        return result;
    }
    public virtual bool IsCollidingAtLocation(Point myLocation, Point point)
    {
        // ReSharper disable once ReplaceWithSingleAssignment.True
        var result = true;

        if (myLocation.X <= point.X) result = false;
        if (myLocation.X + Texture.Width >= point.X) result = false;

        if (myLocation.Y <= point.Y) result = false;
        if (myLocation.Y + Texture.Width >= point.Y) result = false;

        return result;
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
    public Texture2D Texture { get; }
    public float Scale { get; set; }
    public Color TinColor { get; set; }
    #endregion
}