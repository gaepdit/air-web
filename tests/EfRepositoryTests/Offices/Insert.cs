using AirWeb.Domain.Core.Entities;
using AirWeb.TestData.SampleData;

namespace EfRepositoryTests.Offices;

public class Insert
{
    [Test]
    public async Task InsertItem_InSqlite_IncreasesCount()
    {
        // Arrange
        await using var repositoryHelper = await RepositoryHelper.CreateAsync();
        await using var repository = repositoryHelper.GetOfficeRepository();

        var initialCount = repository.Context.Set<Office>().Count();
        var entity = new Office(Guid.NewGuid(), SampleText.ValidName);

        // Act
        await repository.InsertAsync(entity);

        // Assert
        repository.ClearChangeTracker();
        repository.Context.Set<Office>().Count().Should().Be(initialCount + 1);
    }
}
