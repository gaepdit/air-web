using AirWeb.Domain.Compliance.ComplianceEntities.ComplianceMonitoring;
using AirWeb.EfRepository.ComplianceRepositories;
using AirWeb.TestData.Compliance;

namespace EfRepositoryTests.ComplianceMonitoring;

public class GetIncludeProperty
{
    private ComplianceWorkRepository _repository = null!;

    [SetUp]
    public async Task SetUp() => _repository = (await RepositoryHelper.CreateAsync()).GetComplianceWorkRepository();

    [TearDown]
    public void TearDown() => _repository.Dispose();

    [Test]
    public async Task WhenRequestingProperty_ReturnsEntityWithProperty()
    {
        // Arrange
        var expected = ComplianceWorkData.GetData.FirstOrDefault(work => work.Comments.Count > 0);
        if (expected is null) Assert.Inconclusive("Test can only run if at least one Compliance Work has comments.");

        // Act
        var result = await _repository.GetAsync(expected.Id, IComplianceWorkRepository.IncludeComments);

        // Assert
        using var scope = new AssertionScope();
        result.Should().BeEquivalentTo(expected);
        result.Comments.Should().HaveCount(expected.Comments.Count);
    }

    [Test]
    public async Task WhenNotRequestingProperty_ReturnsEntityWithoutProperty()
    {
        // Arrange
        var expected = ComplianceWorkData.GetData.First();

        // Act
        var result = await _repository.GetAsync(expected.Id, []);

        // Assert
        using var scope = new AssertionScope();
        result.Should().BeEquivalentTo(expected, options => options.Excluding(work => work.Comments));
        result.Comments.Should().BeEmpty();
    }
}
