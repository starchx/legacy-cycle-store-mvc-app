using AdventureWorks.Application.Common.Interfaces;

namespace AdventureWorks.Infrastructure.Services;

public class DateTimeService : IDateTime
{
    public DateTime Now => DateTime.Now;
    public DateTime UtcNow => DateTime.UtcNow;
}
