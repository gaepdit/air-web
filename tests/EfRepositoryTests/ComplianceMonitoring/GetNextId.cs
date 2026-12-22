using AirWeb.EfRepository.ComplianceRepositories;

namespace EfRepositoryTests.ComplianceMonitoring;

public class GetNextId
{
    private ComplianceWorkRepository _repository = null!;

    [TearDown]
    public void TearDown() => _repository.Dispose();

    [Test]
    public async Task GivenExistingItems_ReturnsNull()
    {
        // Arrange
        _repository = (await RepositoryHelper.CreateAsync()).GetComplianceWorkRepository();

        // Act
        var result = _repository.GetNextId();

        // Assert
        result.Should().BeNull();
    }

    [Test]
    public async Task GivenEmptyItems_ReturnsNull()
    {
        // Arrange
        _repository = (await RepositoryHelper.CreateAsync()).GetComplianceWorkRepository();
        await _repository.ClearTableAsync();

        // Act
        var result = _repository.GetNextId();

        // Assert
        result.Should().BeNull();
    }
}
