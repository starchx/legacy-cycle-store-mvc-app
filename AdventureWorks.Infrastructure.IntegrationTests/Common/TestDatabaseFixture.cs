using AdventureWorks.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AdventureWorks.Infrastructure.IntegrationTests.Common;

public class TestDatabaseFixture : IDisposable
{
    public ApplicationDbContext Context { get; }

    public TestDatabaseFixture()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        Context = new ApplicationDbContext(options);
        Context.Database.EnsureCreated();
    }

    public void Dispose()
    {
        Context.Database.EnsureDeleted();
        Context.Dispose();
        GC.SuppressFinalize(this);
    }
}
