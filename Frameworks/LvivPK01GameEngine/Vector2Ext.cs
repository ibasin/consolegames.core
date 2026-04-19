using System.Numerics;

namespace LvivPK01GameEngine;

public static class Vector2Ext
{
    public static Point ToPoint(this Vector2 me)
    {
        return new Point(me);
    }
    public static Vector2 Move(this Vector2 me, Go direction, float distance = 1)
    {
        Vector2 vect;
        if (direction == Go.Up) vect = me with { Y = me.Y - distance };
        else if (direction == Go.Down) vect = me with { Y = me.Y + distance };
        else if (direction == Go.Right) vect = me with { X = me.X + distance };
        else if (direction == Go.Left) vect = me with { X = me.X - distance };
        else throw new Exception("Invalid direction");
        return vect;
    }

    public static Vector2 CreateRandom()
    {
        return new Vector2(Random.Shared.Next(Game.CurrentInternal.WindowWidth), Random.Shared.Next(Game.CurrentInternal.WindowHeight));
    }

    public static Vector2 WindowCenter()
    {
        // ReSharper disable PossibleLossOfFraction
        _windowCenter ??= new Vector2(Game.CurrentInternal.WindowWidth / 2, Game.CurrentInternal.WindowHeight / 2);
        // ReSharper restore PossibleLossOfFraction

        return _windowCenter.Value;
    }
    private static Vector2? _windowCenter;
}