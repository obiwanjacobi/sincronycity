using System;

namespace SinCronyCity.Core;

/// <summary>
/// A depth float value between 0.0f and 1.0f.
/// </summary>
internal readonly record struct Depth
{
    private readonly float _value;

    public Depth(float value)
    {
        if (value < 0f || value > 1.0f)
            throw new ArgumentOutOfRangeException(nameof(value),
                "A Depth value must be between 0 and 1.0");

        _value = value;
    }

    public static implicit operator float(Depth depth)
        => depth._value;

    public static implicit operator Depth(float value)
        => new(value);
}
