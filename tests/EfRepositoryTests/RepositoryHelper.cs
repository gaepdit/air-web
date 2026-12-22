using AirWeb.EfRepository.CommonRepositories;
using AirWeb.EfRepository.ComplianceRepositories;
using AirWeb.EfRepository.Contexts;
using AirWeb.EfRepository.Contexts.SeedDevData;
using AirWeb.EfRepository.SbeapRepositories;
using GaEpd.AppLibrary.Domain.Entities;
using GaEpd.AppLibrary.Domain.Repositories.EFRepository;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace EfRepositoryTests;

public sealed class RepositoryHelper : IDisposable, IAsyncDisposable
{
    private readonly AppDbContext _context;

    private RepositoryHelper(DbContextOptions<AppDbContext> options) => _context = new AppDbContext(options);

    public static async Task<RepositoryHelper> CreateAsync()
    {
        const string connString = "Server=(localdb)\\MSSQLLocalDB;Integrated Security=true;Database=AirWebUnitTests";

        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer(connString)
            .LogTo(Console.WriteLine, events: [RelationalEventId.CommandExecuted])
            .EnableDetailedErrors().EnableSensitiveDataLogging();
        var options = optionsBuilder.Options;

        await using var context = new AppDbContext(options);
        await context.Database.EnsureDeletedAsync();
        await context.Database.EnsureCreatedAsync();
        await context.SeedAllData();

        return new RepositoryHelper(options);
    }

    public FceRepository GetFceRepository() => new(_context);
    public CaseFileRepository GetCaseFileRepository() => new(_context);
    public EnforcementActionRepository GetEnforcementActionRepository() => new(_context);
    public ComplianceWorkRepository GetComplianceWorkRepository() => new(_context);
    public OfficeRepository GetOfficeRepository() => new(_context);
    public FceCommentRepository GetFceCommentRepository() => new(_context);
    public CaseworkRepository GetCaseworkRepository() => new(_context);
    public CustomerRepository GetCustomerRepository() => new(_context);
    public ContactRepository GetContactRepository() => new(_context);

    public void Dispose() => _context.Dispose();
    public async ValueTask DisposeAsync() => await _context.DisposeAsync();
}

public static class RepositoryHelperExtensions
{
    public static async Task ClearTableAsync<TEntity, TKey, TContext>(
        this BaseRepository<TEntity, TKey, TContext> repository)
        where TEntity : Entity<TKey>
        where TKey : IEquatable<TKey>
        where TContext : DbContext
    {
        repository.Context.RemoveRange(repository.Context.Set<TEntity>());
        await repository.Context.SaveChangesAsync();
        repository.Context.ChangeTracker.Clear();
    }

    public static void ClearChangeTracker<TEntity, TKey, TContext>(
        this BaseRepository<TEntity, TKey, TContext> repository)
        where TEntity : class, IEntity<TKey>
        where TKey : IEquatable<TKey>
        where TContext : DbContext
    {
        repository.Context.ChangeTracker.Clear();
    }
}
