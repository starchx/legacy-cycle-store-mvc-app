namespace AdventureWorks.Domain.ValueObjects;

public class Color : ValueObject
{
    public string Value { get; private set; }

    private Color() 
    { 
        Value = string.Empty;
    }

    public Color(string value)
    {
        Value = value ?? string.Empty;
    }

    public static Color From(string value)
    {
        return new Color(value);
    }

    public static implicit operator string(Color color)
    {
        return color.Value;
    }

    public static explicit operator Color(string value)
    {
        return new Color(value);
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString()
    {
        return Value;
    }
}
