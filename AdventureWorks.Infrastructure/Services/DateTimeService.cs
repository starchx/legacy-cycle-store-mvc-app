using AdventureWorks.Application.Common.Interfaces;

namespace AdventureWorks.Infrastructure.Services;

public class DateTimeService : IDateTime
{
    public DateTime UtcNow => DateTime.UtcNow;
}
