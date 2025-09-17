using System;
using System.Runtime.CompilerServices;
using Microsoft.Xna.Framework;

namespace SinCronyCity.Core.Isometric;

public struct Size : IEquatable<Size>
{
    private static readonly Size EmptySize;
    public static Size Empty => EmptySize;

    public int Width;
    public int Height;

    public Size(int width, int height)
    {
        Width = width;
        Height = height;
    }

    public Size(int widthAndHeight)
    {
        Width = widthAndHeight;
        Height = widthAndHeight;
    }

    public static Size operator +(Size value1, Size value2)
        => new Size(value1.Width + value2.Width, value1.Height + value2.Height);

    public static Size operator -(Size value1, Size value2)
        => new Size(value1.Width - value2.Width, value1.Height - value2.Height);

    public static bool operator ==(Size a, Size b)
        => a.Equals(b);

    public static bool operator !=(Size a, Size b)
        => !a.Equals(b);

    public override bool Equals(object obj)
    {
        if (obj is Size)
        {
            return Equals((Size)obj);
        }

        return false;
    }

    public bool Equals(Size other)
    {
        if (Width == other.Width)
        {
            return Height == other.Height;
        }

        return false;
    }

    public override int GetHashCode()
        => (17 * 23 + Width.GetHashCode()) * 23 + Height.GetHashCode();

    public override string ToString()
        => $"{{Width: {Width} Height: {Height} }}";

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Vector2 ToVector2()
        => new Vector2(Width, Height);
}
