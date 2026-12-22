using AirWeb.EfRepository.ComplianceRepositories;

namespace EfRepositoryTests.Fces;

public class GetNextId
{
    private FceRepository _repository = null!;

    [TearDown]
    public void TearDown() => _repository.Dispose();

    [Test]
    public async Task GivenExistingItems_ReturnsNull()
    {
        // Arrange
        _repository = (await RepositoryHelper.CreateAsync()).GetFceRepository();

        // Act
        var result = _repository.GetNextId();

        // Assert
        result.Should().BeNull();
    }


    [Test]
    public async Task GivenEmptyItems_ReturnsNull()
    {
        // Arrange
        _repository = (await RepositoryHelper.CreateAsync()).GetFceRepository();
        await _repository.ClearTableAsync();

        // Act
        var result = _repository.GetNextId();

        // Assert
        result.Should().BeNull();
    }
}
