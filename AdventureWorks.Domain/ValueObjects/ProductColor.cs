namespace AdventureWorks.Domain.ValueObjects;

public class ProductColor : ValueObject
{
    public string Value { get; private set; }

    private ProductColor()
    {
        Value = string.Empty;
    }

    private ProductColor(string value)
    {
        Value = value;
    }

    public static ProductColor From(string color)
    {
        if (string.IsNullOrWhiteSpace(color))
        {
            return new ProductColor(string.Empty);
        }

        return new ProductColor(color);
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    public override string ToString() => Value;

    public static implicit operator string(ProductColor color) => color.Value;
}
