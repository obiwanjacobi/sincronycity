using System;

namespace SinCronyCity.Core;

/// <summary>
/// A float value between 0.0f and 1.0f.
/// </summary>
internal record struct NormalizedFloat
{
    private float _value;

    public float Value
    {
        get => _value;
        init
        {
            if (value < 0f || value > 1.0f)
            {
                throw new ArgumentOutOfRangeException(nameof(value),
                    "Value must be between 0 and 1.0");
            }
            _value = value;
        }
    }

    public NormalizedFloat(float value)
    {
        Value = value;
    }

    public static implicit operator float(NormalizedFloat normalized)
        => normalized.Value;

    public static implicit operator NormalizedFloat(float value)
        => new(value);
}
