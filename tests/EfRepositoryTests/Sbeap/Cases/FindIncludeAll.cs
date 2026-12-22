using AirWeb.EfRepository.SbeapRepositories;
using AirWeb.TestData.Sbeap;

namespace EfRepositoryTests.Sbeap.Cases;

public class FindIncludeAll
{
    private CaseworkRepository _repository = null!;

    [SetUp]
    public async Task SetUp() => _repository = (await RepositoryHelper.CreateAsync()).GetCaseworkRepository();

    [TearDown]
    public async Task TearDown() => await _repository.DisposeAsync();

    [Test]
    public async Task WhenItemExists_ReturnsItem()
    {
        var item = CaseworkData.GetCases.First();
        item.ActionItems.RemoveAll(e => e.IsDeleted);
        var result = await _repository.FindIncludeAllAsync(item.Id);
        result.Should().BeEquivalentTo(item, opts => opts
            .IgnoringCyclicReferences()
            .Excluding(e => e.Customer.Contacts)
            .Excluding(e => e.Customer.Cases)
            .For(e => e.ActionItems).Exclude(i => i.EnteredBy)
        );
    }

    [Test]
    public async Task WhenDoesNotExist_ReturnsNull()
    {
        var result = await _repository.FindIncludeAllAsync(Guid.Empty);
        result.Should().BeNull();
    }
}
