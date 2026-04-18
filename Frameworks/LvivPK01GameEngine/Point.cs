using System.Numerics;
using System.Reflection;

namespace LvivPK01GameEngine;

public struct Point : IEquatable<Point>
{
    #region Embedded Types
    public readonly struct PointViolations
    {
        #region Constructors
        public PointViolations(bool xMinusViolation, bool xPlusViolation, bool yMinusViolation, bool yPlusViolation)
        {
            XMinusViolation = xMinusViolation;
            XPlusViolation = xPlusViolation;
            YMinusViolation = yMinusViolation;
            YPlusViolation = yPlusViolation;
        }
        public PointViolations(PointViolations other)
        {
            XMinusViolation = other.XMinusViolation;
            XPlusViolation = other.XPlusViolation;
            YMinusViolation = other.YMinusViolation;
            YPlusViolation = other.YPlusViolation;
        }
        public PointViolations(Point point) : this(false, false, false, false)
        {
            if (point.X > Game.CurrentInternal.WindowWidth - 1) XPlusViolation = true;
            else if (point.X < 0) XMinusViolation = true;

            if (point.Y > Game.CurrentInternal.WindowHeight - 1) YPlusViolation = true;
            else if (point.Y < 0) YMinusViolation = true;
        }
        #endregion

        #region Properties
        public bool IsInViolation => XMinusViolation || XPlusViolation || YMinusViolation || YPlusViolation;
        public bool XMinusViolation { get; }
        public bool XPlusViolation { get; }
        public bool YMinusViolation { get; }
        public bool YPlusViolation { get; }
        #endregion
    }
    #endregion

    #region Constructors
    public Point(int x, int y)
    {
        X = x;
        Y = y;
        _violations = null;
    }
    public Point(Vector2 vector) : this((int)Math.Round(vector.X), (int)Math.Round(vector.Y)) { }
    public Point(Point other) : this(other.X, other.Y) { }

    public static Point CreateRandom()
    {
        return new Point(Random.Shared.Next(Game.CurrentInternal.WindowWidth), Random.Shared.Next(Game.CurrentInternal.WindowHeight));
    }
    #endregion

    #region Overrides
    public override string ToString()
    {
        return $"({X},{Y})";
    }
    #endregion

    #region Operator Overloading
    public static Point operator +(Point a, Point b)
    {
        return new Point(a.X + b.X, a.Y + b.Y);
    }
    public static Point operator -(Point a, Point b)
    {
        return new Point(a.X - b.X, a.Y - b.Y);
    }
    public static bool operator ==(Point obj1, Point obj2)
    {
        return obj1.X == obj2.X && obj1.Y == obj2.Y;
    }
    public static bool operator !=(Point obj1, Point obj2)
    {
        return !(obj1.X == obj2.X && obj1.Y == obj2.Y);
    }
    public bool Equals(Point other)
    {
        return X == other.X && Y == other.Y;
    }
    public override bool Equals(object? obj)
    {
        if (ReferenceEquals(null, obj)) return false;
        return obj is Point other && Equals(other);
    }
    public override int GetHashCode()
    {
        unchecked { return (X * 397) ^ Y; }
    }
    #endregion

    #region Methods
    public Point Move(Go direction, int distance = 1)
    {
        Point point;
        if (direction == Go.Up) point = new Point(X, Y - distance);
        else if (direction == Go.Down) point = new Point(X, Y + distance);
        else if (direction == Go.Right) point = new Point(X + distance, Y);
        else if (direction == Go.Left) point = new Point(X - distance, Y);
        else throw new Exception("Invalid direction");
        return point;
    }
    public Point CorrectViolations()
    {
        int x, y;

        if (X > Game.CurrentInternal.WindowWidth - 1) x = Game.CurrentInternal.WindowWidth - 1;
        else if (X < 0) x = 0;
        else x = X;

        if (Y > Game.CurrentInternal.WindowHeight - 1) y = Game.CurrentInternal.WindowHeight - 1;
        else if (Y < 0) y = 0;
        else y = Y;

        return new Point(x, y);
    }
    public void SetCursorPosition()
    {
        if (IsClassADerivedFromClassB(Game.CurrentInternal.GetType(), typeof(ConsoleGame<>))) Console.SetCursorPosition(X, Y);
        else throw new Exception("SetCursorPosition() is called for a GraphicGame");
    }
    public Vector2 ToVector2()
    {
        return new Vector2(X, Y);
    }

    private static bool IsClassADerivedFromClassB(Type a, Type b)
    {
        return IfClassADerivedFromClassBGetFullGenericBaseTypeOfB(a, b) != null;
    }
    private static Type? IfClassADerivedFromClassBGetFullGenericBaseTypeOfB(Type a, Type b)
    {
        if (a == b) return a;

        //var aBaseType = a.BaseType;
        var aBaseType = a.GetTypeInfo().BaseType;

        if (aBaseType == null) return null;

        if (b.GetTypeInfo().IsGenericTypeDefinition && aBaseType.GetTypeInfo().IsGenericType)
        {
            if (aBaseType.GetGenericTypeDefinition() == b) return aBaseType;
        }
        else
        {
            if (aBaseType == b) return aBaseType;
        }
        return IfClassADerivedFromClassBGetFullGenericBaseTypeOfB(aBaseType, b);
    }
    #endregion

    #region Properties
    public static Point Zero { get; } = new(0, 0);
    public static Point WindowCenter { get; } = new (Game.CurrentInternal.WindowWidth / 2, Game.CurrentInternal.WindowHeight / 2);

    public int X { get; }
    public int Y { get; }

    public PointViolations Violations
    {
        get
        {
            if (_violations == null) _violations = new PointViolations(this);
            return _violations.Value;
        }
    }
    private PointViolations? _violations;
    #endregion
}