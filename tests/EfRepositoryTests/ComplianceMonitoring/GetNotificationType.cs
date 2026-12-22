using AirWeb.EfRepository.ComplianceRepositories;
using AirWeb.TestData.Compliance;

namespace EfRepositoryTests.ComplianceMonitoring;

public class GetNotificationType
{
    private ComplianceWorkRepository _repository = null!;

    [SetUp]
    public async Task SetUp() => _repository = (await RepositoryHelper.CreateAsync()).GetComplianceWorkRepository();

    [TearDown]
    public void TearDown() => _repository.Dispose();

    [Test]
    public async Task GivenExistingItem_ReturnsTrue()
    {
        // Arrange
        var notificationType = NotificationTypeData.GetData[0];

        // Act
        var result = await _repository.GetNotificationTypeAsync(notificationType.Id);

        // Assert
        result.Should().BeEquivalentTo(notificationType);
    }

    [Test]
    public async Task GivenNonexistentId_Throws()
    {
        // Act
        var func = async () => await _repository.GetNotificationTypeAsync(Guid.Empty);

        // Assert
        await func.Should().ThrowAsync<InvalidOperationException>();
    }
}
