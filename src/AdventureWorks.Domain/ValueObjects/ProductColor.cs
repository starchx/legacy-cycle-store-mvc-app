using AdventureWorks.Domain.Common;
using AdventureWorks.Domain.Exceptions;

namespace AdventureWorks.Domain.ValueObjects;

public class ProductColor : ValueObject
{
    public string Value { get; private set; }

    private ProductColor(string value)
    {
        Value = value;
    }

    public static ProductColor From(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return new ProductColor(string.Empty);
        }

        var color = new ProductColor(value);

        if (!SupportedColours.Contains(color))
        {
            throw new UnsupportedColourException(value);
        }

        return color;
    }

    public static ProductColor Black => new("Black");
    public static ProductColor Blue => new("Blue");
    public static ProductColor Grey => new("Grey");
    public static ProductColor Multi => new("Multi");
    public static ProductColor Red => new("Red");
    public static ProductColor Silver => new("Silver");
    public static ProductColor White => new("White");
    public static ProductColor Yellow => new("Yellow");

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public static implicit operator string(ProductColor color)
    {
        return color.Value;
    }

    public static explicit operator ProductColor(string value)
    {
        return From(value);
    }

    private static readonly IEnumerable<ProductColor> SupportedColours = new[]
    {
        Black, Blue, Grey, Multi, Red, Silver, White, Yellow
    };
}
