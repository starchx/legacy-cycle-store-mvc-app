namespace AdventureWorks.Domain.Events;

public record ProductPriceChanged(
    int ProductId, 
    decimal OldListPrice, 
    decimal NewListPrice, 
    decimal OldStandardCost, 
    decimal NewStandardCost, 
    DateTime ChangedAt);
