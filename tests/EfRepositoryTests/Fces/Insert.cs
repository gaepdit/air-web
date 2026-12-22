using AirWeb.Domain.Compliance.ComplianceEntities.Fces;
using IaipDataService.Facilities;

namespace EfRepositoryTests.Fces;

public class Insert
{
    private readonly FacilityId _facilityId = (FacilityId)"001-00001";

    [Test]
    public async Task InsertItem_IncreasesCount()
    {
        // Arrange
        await using var repository = (await RepositoryHelper.CreateAsync()).GetFceRepository();

        var initialCount = repository.Context.Set<Fce>().Count();
        var entity = new Fce(null, _facilityId, 2000);

        // Act
        await repository.InsertAsync(entity);

        // Assert
        repository.ClearChangeTracker();
        repository.Context.Set<Fce>().Count().Should().Be(initialCount + 1);
    }
}
