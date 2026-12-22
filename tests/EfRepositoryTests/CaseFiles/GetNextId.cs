using AirWeb.EfRepository.ComplianceRepositories;

namespace EfRepositoryTests.CaseFiles;

public class GetNextId
{
    private CaseFileRepository _repository = null!;

    [TearDown]
    public void TearDown() => _repository.Dispose();

    [Test]
    public async Task GivenExistingItems_ReturnsNull()
    {
        // Arrange
        _repository = (await RepositoryHelper.CreateAsync()).GetCaseFileRepository();

        // Act
        var result = _repository.GetNextId();

        // Assert
        result.Should().BeNull();
    }


    [Test]
    public async Task GivenEmptyItems_ReturnsNull()
    {
        // Arrange
        _repository = (await RepositoryHelper.CreateAsync()).GetCaseFileRepository();
        await _repository.ClearTableAsync();

        // Act
        var result = _repository.GetNextId();

        // Assert
        result.Should().BeNull();
    }
}
