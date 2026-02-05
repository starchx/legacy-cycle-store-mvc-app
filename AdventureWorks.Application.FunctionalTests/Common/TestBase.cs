using AdventureWorks.Application.Common.Interfaces;
using AdventureWorks.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace AdventureWorks.Application.FunctionalTests.Common;

public class TestBase : IDisposable
{
    protected readonly Mock<IApplicationDbContext> MockDbContext;

    public TestBase()
    {
        MockDbContext = new Mock<IApplicationDbContext>();
    }

    protected Mock<DbSet<T>> CreateMockDbSet<T>(List<T> data) where T : class
    {
        var queryable = data.AsQueryable();
        var mockSet = new Mock<DbSet<T>>();
        
        mockSet.As<IQueryable<T>>().Setup(m => m.Provider).Returns(queryable.Provider);
        mockSet.As<IQueryable<T>>().Setup(m => m.Expression).Returns(queryable.Expression);
        mockSet.As<IQueryable<T>>().Setup(m => m.ElementType).Returns(queryable.ElementType);
        mockSet.As<IQueryable<T>>().Setup(m => m.GetEnumerator()).Returns(() => queryable.GetEnumerator());
        
        return mockSet;
    }

    public void Dispose()
    {
        // Cleanup if needed
        GC.SuppressFinalize(this);
    }
}
