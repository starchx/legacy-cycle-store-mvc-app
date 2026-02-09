namespace AdventureWorks.Domain.Events;

public class ProductCreatedEvent
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }

    public ProductCreatedEvent(int productId, string productName, DateTime createdDate)
    {
        ProductId = productId;
        ProductName = productName;
        CreatedDate = createdDate;
    }
}
