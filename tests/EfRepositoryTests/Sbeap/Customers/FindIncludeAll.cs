using AirWeb.EfRepository.SbeapRepositories;
using AirWeb.TestData.Sbeap;

namespace EfRepositoryTests.Sbeap.Customers;

public class FindIncludeAll
{
    private CustomerRepository _repository = null!;

    [SetUp]
    public async Task SetUp() => _repository = (await RepositoryHelper.CreateAsync()).GetCustomerRepository();

    [TearDown]
    public async Task TearDown() => await _repository.DisposeAsync();

    [Test]
    public async Task WhenItemExists_ReturnsItem()
    {
        var item = CustomerData.GetCustomers.First();
        item.Contacts.RemoveAll(c => c.IsDeleted);

        var result = await _repository.FindIncludeAllAsync(item.Id, true);

        result.Should().BeEquivalentTo(item, opts => opts
            .IgnoringCyclicReferences()
            .For(e => e.Cases).Exclude(i => i.ActionItems)
            .For(e => e.Contacts).Exclude(i => i.EnteredBy)
        );
    }

    [Test]
    public async Task WhenDoesNotExist_ReturnsNull()
    {
        var result = await _repository.FindIncludeAllAsync(Guid.Empty, true);
        result.Should().BeNull();
    }
}
