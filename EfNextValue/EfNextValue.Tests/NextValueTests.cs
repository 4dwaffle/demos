using Microsoft.EntityFrameworkCore;
using Testcontainers.MsSql;
using Xunit;

namespace EfNextValue.Tests;

public sealed class NextValueTests : IAsyncLifetime
{
    private readonly MsSqlContainer sqlServer = new MsSqlBuilder(
            "mcr.microsoft.com/mssql/server:2025-latest")
        .Build();

    public Task InitializeAsync() => sqlServer.StartAsync();

    public Task DisposeAsync() => sqlServer.DisposeAsync().AsTask();

    [Fact]
    public async Task Can_get_sequence_value_before_inserting_entity()
    {
        // Arrange
        await using var db = CreateDbContext();

        await db.Database.EnsureCreatedAsync();
        await db.Database.ExecuteSqlRawAsync("CREATE SCHEMA [Schema]");
        await db.Database.ExecuteSqlRawAsync(
            "CREATE SEQUENCE [Schema].[Custom Value] AS bigint START WITH 1000 INCREMENT BY 1");

        // Act
        // SingleAsync would compose a derived table around this query. SQL Server
        // prohibits NEXT VALUE FOR inside derived tables, so materialize the
        // uncomposed SQL first and check its cardinality in memory.
        var values = await db.Database
            .SqlQuery<long>($"SELECT NEXT VALUE FOR [Schema].[Custom Value]")
            .ToListAsync();
        var nextValue = values.Single();

        var entity = new ExampleEntity
        {
            Id = nextValue,
            Name = "Inserted with a manually allocated sequence value"
        };

        db.Add(entity);
        await db.SaveChangesAsync();

        // Assert
        var savedEntity = await db.Examples.SingleAsync();

        Assert.Equal(1000, nextValue);
        Assert.Equal(nextValue, savedEntity.Id);
        Assert.Equal(entity.Name, savedEntity.Name);
    }

    private ExampleDbContext CreateDbContext()
    {
        var options = new DbContextOptionsBuilder<ExampleDbContext>()
            .UseSqlServer(sqlServer.GetConnectionString())
            .Options;

        return new ExampleDbContext(options);
    }
}
