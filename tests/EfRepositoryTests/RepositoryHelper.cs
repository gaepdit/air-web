using AirWeb.Domain.Sbeap.Entities.Cases;
using AirWeb.Domain.Sbeap.Entities.Contacts;
using AirWeb.Domain.Sbeap.Entities.Customers;
using AirWeb.EfRepository.CommonRepositories;
using AirWeb.EfRepository.ComplianceRepositories;
using AirWeb.EfRepository.Contexts;
using AirWeb.EfRepository.Contexts.SeedDevData;
using AirWeb.EfRepository.SbeapRepositories;
using GaEpd.AppLibrary.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;
using TestSupport.EfHelpers;

namespace EfRepositoryTests;

/// <summary>
/// <para>
/// This class can be used to create a new database for each unit test.
/// </para>
/// <para>
/// Use the <see cref="CreateRepositoryHelper"/> method to set up a Sqlite database.
/// </para>
/// <para>
/// If SQL Server-specific features need to be tested, then use <see cref="CreateSqlServerRepositoryHelper"/>.
/// </para>
/// </summary>
public sealed class RepositoryHelper : IDisposable, IAsyncDisposable
{
    public AppDbContext Context { get; private set; } = null!;

    private readonly DbContextOptions<AppDbContext> _options;

    /// <summary>
    /// Constructor used by <see cref="CreateRepositoryHelper"/>.
    /// </summary>
    private RepositoryHelper()
    {
        _options = SqliteInMemory.CreateOptions<AppDbContext>(
            // Uncomment the following line to log SQL statements:
            // builder => builder.LogTo(Console.WriteLine, events: [RelationalEventId.CommandExecuted])
            // Uncomment the following line for detailed errors:
            // builder => builder.EnableDetailedErrors().EnableSensitiveDataLogging()
        );
        using var context = new AppDbContext(_options);
        context.Database.EnsureClean();
        DbSeedDataHelpers.SeedAllData(context);
    }

    /// <summary>
    /// Constructor used by <see cref="CreateSqlServerRepositoryHelper"/>.
    /// </summary>
    /// <param name="callingClass">The class of the unit test method requesting the Repository Helper.</param>
    /// <param name="callingMember">The unit test method requesting the Repository Helper.</param>
    private RepositoryHelper(object callingClass, string callingMember)
    {
        _options = callingClass.CreateUniqueMethodOptions<AppDbContext>(builder: builder =>
            {
                builder.UseSqlServer();
#pragma warning disable S125
                // Uncomment the following line to log SQL statements:
                // builder.LogTo(Console.WriteLine, events: [RelationalEventId.CommandExecuted]);
#pragma warning restore S125
            },
            callingMember);
        using var context = new AppDbContext(_options);
        context.Database.EnsureClean();
        DbSeedDataHelpers.SeedAllData(context);
    }

    /// <summary>
    /// Creates a new Sqlite database and returns a RepositoryHelper.
    /// </summary>
    /// <example>
    /// <para>
    /// Create an instance of a <c>RepositoryHelper</c> and a <c>Repository</c> like this:
    /// </para>
    /// <code>
    /// using var repositoryHelper = RepositoryHelper.CreateRepositoryHelper();
    /// using var repository = repositoryHelper.GetOfficeRepository();
    /// </code>
    /// </example>
    /// <returns>A <see cref="RepositoryHelper"/> with an empty Sqlite database.</returns>
    public static RepositoryHelper CreateRepositoryHelper() => new();

    /// <summary>
    /// <para>
    /// Creates a SQL Server database and returns a RepositoryHelper. Use of this method requires that
    /// an "appsettings.json" exists in the project root with a connection string named "UnitTestConnection".
    /// </para>
    /// <para>
    /// (The "<c>callingClass</c>" and "<c>callingMember</c>" parameters are used to generate a unique
    /// database for each unit test method.)
    /// </para>
    /// </summary>
    /// <example>
    /// <para>
    /// Create an instance of a <c>RepositoryHelper</c> and a <c>Repository</c> like this:
    /// </para>
    /// <code>
    /// using var repositoryHelper = RepositoryHelper.CreateSqlServerRepositoryHelper(this);
    /// using var repository = repositoryHelper.GetOfficeRepository();
    /// </code>
    /// </example>
    /// <param name="callingClass">
    /// Enter "<c>this</c>". The class of the unit test method requesting the Repository Helper.
    /// </param>
    /// <param name="callingMember">
    /// Do not enter. The unit test method requesting the Repository Helper. This is filled in by the compiler.
    /// </param>
    /// <returns>A <see cref="RepositoryHelper"/> with a clean SQL Server database.</returns>
    public static RepositoryHelper CreateSqlServerRepositoryHelper(
        object callingClass, [CallerMemberName] string callingMember = "") =>
        new(callingClass, callingMember);

    /// <summary>
    /// Stops tracking all currently tracked entities.
    /// See https://github.com/JonPSmith/EfCore.TestSupport/wiki/Using-SQLite-in-memory-databases#1-best-approach-one-instance-and-use-changetrackerclear
    /// </summary>
    public void ClearChangeTracker() => Context.ChangeTracker.Clear();

    /// <summary>
    /// Deletes all data from the EF database table for the specified entity.
    /// </summary>
    /// <typeparam name="TEntity">The entity whose data is to be deleted.</typeparam>
    /// <typeparam name="TKey">The type of the primary key.</typeparam>
    public async Task ClearTableAsync<TEntity, TKey>()
        where TEntity : Entity<TKey>
        where TKey : IEquatable<TKey>
    {
        Context.RemoveRange(Context.Set<TEntity>());
        await Context.SaveChangesAsync();
        ClearChangeTracker();
    }

    public FceRepository GetFceRepository()
    {
        Context = new AppDbContext(_options);
        return new FceRepository(Context);
    }

    public CaseFileRepository GetCaseFileRepository()
    {
        Context = new AppDbContext(_options);
        return new CaseFileRepository(Context);
    }

    public EnforcementActionRepository GetEnforcementActionRepository()
    {
        Context = new AppDbContext(_options);
        return new EnforcementActionRepository(Context);
    }

    public ComplianceWorkRepository GetComplianceWorkRepository()
    {
        Context = new AppDbContext(_options);
        return new ComplianceWorkRepository(Context);
    }

    public NotificationTypeRepository GetNotificationTypeRepository()
    {
        Context = new AppDbContext(_options);
        return new NotificationTypeRepository(Context);
    }

    public OfficeRepository GetOfficeRepository()
    {
        Context = new AppDbContext(_options);
        return new OfficeRepository(Context);
    }

    public FceCommentRepository GetFceCommentRepository()
    {
        Context = new AppDbContext(_options);
        return new FceCommentRepository(Context);
    }

    public ICaseworkRepository GetCaseworkRepository()
    {
        Context = new AppDbContext(_options);
        return new CaseworkRepository(Context);
    }

    public ICustomerRepository GetCustomerRepository()
    {
        Context = new AppDbContext(_options);
        return new CustomerRepository(Context);
    }

    public IContactRepository GetContactRepository()
    {
        Context = new AppDbContext(_options);
        return new ContactRepository(Context);
    }

    public void Dispose() => Context.Dispose();
    public async ValueTask DisposeAsync() => await Context.DisposeAsync();
}
