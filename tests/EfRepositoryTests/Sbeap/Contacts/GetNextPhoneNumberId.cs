using AirWeb.EfRepository.SbeapRepositories;

namespace EfRepositoryTests.Sbeap.Contacts;

public class GetNextPhoneNumberId
{
    private ContactRepository _repository = null!;

    [SetUp]
    public async Task SetUp() => _repository = (await RepositoryHelper.CreateAsync()).GetContactRepository();

    [TearDown]
    public async Task TearDown() => await _repository.DisposeAsync();

    [Test]
    public void GivenEF_ReturnsZero()
    {
        _repository.GetNextPhoneNumberId().Should().Be(0);
    }
}
