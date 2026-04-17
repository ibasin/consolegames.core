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
    public virtual bool Draw(Point location)
    {
        var result = IsFullyValidAtLocation(location);
        Raylib.DrawTextureEx(Texture, location.ToVector2(), Rotation, Scale, TintColor);
        return result;
    }
    public virtual bool Erase(Point location, Color bgColor)
    {
        var result = IsFullyValidAtLocation(location);
        Raylib.DrawRectangle(location.X, location.Y, Size.X, Size.Y, bgColor);
        return result;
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

public class GraphicAnimatedSprite
{
    #region Constructors
    public GraphicAnimatedSprite(Texture2D[] frames, float scale = 1.0f)
    {
        Frames = frames;
        Scale = scale;
    }
    #endregion

    #region Methods
    public virtual bool Draw(Point location, int frameIdx)
    {
        var result = IsFullyValidAtLocation(location);
        Raylib.DrawTextureEx(Frames[frameIdx], location.ToVector2(), Rotation, Scale, TintColor);
        return result;
    }
    public virtual bool Erase(Point location, Color bgColor)
    {
        var result = IsFullyValidAtLocation(location);
        Raylib.DrawRectangle(location.X, location.Y, Size.X, Size.Y, bgColor);
        return result;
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

    public virtual Point Size
    {
        get
        {
            if (_size == null)
            {
                var maxX = 0;
                var maxY = 0;

                foreach (var frame in Frames)
                {
                    var frameX = (int)(frame.Width * Scale);
                    var frameY = (int)(frame.Height * Scale);
                    
                    if (frameX > maxX) maxX = frameX;
                    if (frameY > maxY) maxY = frameY;
                }

                _size = new Point(maxX, maxY);
            }
            return _size.Value;
        }
    }
    private Point? _size; 
    #endregion

    #region Properties
    public Texture2D[] Frames { get; set; }
    public float Scale { get; set; }
    public Color TintColor { get; set; } = Color.White;
    public float Rotation { get; set; } = 0;
    #endregion

}