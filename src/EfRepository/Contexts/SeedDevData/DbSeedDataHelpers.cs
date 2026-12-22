using AirWeb.Domain.Compliance.ComplianceEntities.ComplianceMonitoring;
using AirWeb.Domain.Compliance.EnforcementEntities.EnforcementActions;
using AirWeb.Domain.Sbeap.ValueObjects;
using AirWeb.TestData.Compliance;
using AirWeb.TestData.Enforcement;
using AirWeb.TestData.Identity;
using AirWeb.TestData.Sbeap;

namespace AirWeb.EfRepository.Contexts.SeedDevData;

public static class DbSeedDataHelpers
{
    public static async Task SeedAllData(this AppDbContext context)
    {
        ClearAllStaticData();
        await SeedOfficeData(context);
        await SeedIdentityData(context);

        await SeedFceData(context);
        await SeedNotificationTypeData(context);
        await SeedComplianceWorkData(context);
        await SeedCaseFileData(context);
        await SeedEnforcementActionData(context);

        await SeedSbeapData(context);
    }

    private static void ClearAllStaticData()
    {
        CaseFileData.ClearData();
        EnforcementActionData.ClearData();
        FceData.ClearData();
        ComplianceWorkData.ClearData();
        NotificationTypeData.ClearData();

        ContactData.ClearData();
        CaseworkData.ClearData();
        AgencyData.ClearData();
        ActionItemData.ClearData();
        ActionItemTypeData.ClearData();
        CustomerData.ClearData();

        OfficeData.ClearData();
        UserData.ClearData();
    }

    private static async Task SeedCaseFileData(AppDbContext context)
    {
        if (await context.EnforcementCaseFiles.AnyAsync()) return;

        if (context.Database.ProviderName == AppDbContext.SqlServerProvider)
        {
            await context.Database.BeginTransactionAsync();
            await context.Database.ExecuteSqlRawAsync(
                $"SET IDENTITY_INSERT {nameof(AppDbContext.EnforcementCaseFiles)} ON");
        }

        context.EnforcementCaseFiles.AddRange(CaseFileData.GetData);
        await context.SaveChangesAsync();

        if (context.Database.ProviderName == AppDbContext.SqlServerProvider)
        {
            await context.Database.ExecuteSqlRawAsync(
                $"SET IDENTITY_INSERT {nameof(AppDbContext.EnforcementCaseFiles)} OFF");
            await context.Database.CommitTransactionAsync();
        }
    }

    private static async Task SeedEnforcementActionData(AppDbContext context)
    {
        if (!await context.AdministrativeOrders.AnyAsync())
            context.AdministrativeOrders.AddRange(EnforcementActionData.GetData.OfType<AdministrativeOrder>());

        if (!await context.ConsentOrders.AnyAsync())
            context.ConsentOrders.AddRange(EnforcementActionData.GetData.OfType<ConsentOrder>());

        if (!await context.InformationalLetters.AnyAsync())
            context.InformationalLetters.AddRange(EnforcementActionData.GetData.OfType<InformationalLetter>());

        if (!await context.LettersOfNoncompliance.AnyAsync())
            context.LettersOfNoncompliance.AddRange(EnforcementActionData.GetData.OfType<LetterOfNoncompliance>());

        if (!await context.NoFurtherActionLetters.AnyAsync())
            context.NoFurtherActionLetters.AddRange(EnforcementActionData.GetData.OfType<NoFurtherActionLetter>());

        if (!await context.NoticesOfViolation.AnyAsync())
            context.NoticesOfViolation.AddRange(EnforcementActionData.GetData.OfType<NoticeOfViolation>());

        if (!await context.NovNfaLetters.AnyAsync())
            context.NovNfaLetters.AddRange(EnforcementActionData.GetData.OfType<NovNfaLetter>());

        if (!await context.ProposedConsentOrders.AnyAsync())
            context.ProposedConsentOrders.AddRange(EnforcementActionData.GetData.OfType<ProposedConsentOrder>());

        await context.SaveChangesAsync();
    }

    private static async Task SeedFceData(AppDbContext context)
    {
        if (await context.Fces.AnyAsync()) return;

        if (context.Database.ProviderName == AppDbContext.SqlServerProvider)
        {
            await context.Database.BeginTransactionAsync();
            await context.Database.ExecuteSqlRawAsync($"SET IDENTITY_INSERT {nameof(AppDbContext.Fces)} ON");
        }

        context.Fces.AddRange(FceData.GetData);
        await context.SaveChangesAsync();

        if (context.Database.ProviderName == AppDbContext.SqlServerProvider)
        {
            await context.Database.ExecuteSqlRawAsync($"SET IDENTITY_INSERT {nameof(AppDbContext.Fces)} OFF");
            await context.Database.CommitTransactionAsync();
        }
    }

    private static async Task SeedNotificationTypeData(AppDbContext context)
    {
        if (await context.NotificationTypes.AnyAsync()) return;
        context.NotificationTypes.AddRange(NotificationTypeData.GetData);
        await context.SaveChangesAsync();
    }

    private static async Task SeedComplianceWorkData(AppDbContext context)
    {
        if (context.Database.ProviderName == AppDbContext.SqlServerProvider)
        {
            await context.Database.BeginTransactionAsync();
            await context.Database.ExecuteSqlRawAsync($"SET IDENTITY_INSERT {nameof(ComplianceWork)} ON");
        }

        if (!await context.Accs.AnyAsync())
            context.Accs.AddRange(ComplianceWorkData.GetData
                .Where(work => work is AnnualComplianceCertification)
                .Cast<AnnualComplianceCertification>());

        if (!await context.Inspections.AnyAsync())
            context.Inspections.AddRange(ComplianceWorkData.GetData
                .Where(work => work is Inspection)
                .Cast<Inspection>());

        if (!await context.Notifications.AnyAsync())
            context.Notifications.AddRange(ComplianceWorkData.GetData
                .Where(work => work is Notification)
                .Cast<Notification>());

        if (!await context.PermitRevocations.AnyAsync())
            context.PermitRevocations.AddRange(ComplianceWorkData.GetData
                .Where(work => work is PermitRevocation)
                .Cast<PermitRevocation>());

        if (!await context.Reports.AnyAsync())
            context.Reports.AddRange(ComplianceWorkData.GetData
                .Where(work => work is Report)
                .Cast<Report>());

        if (!await context.RmpInspections.AnyAsync())
            context.RmpInspections.AddRange(ComplianceWorkData.GetData
                .Where(work => work is RmpInspection)
                .Cast<RmpInspection>());

        if (!await context.SourceTestReviews.AnyAsync())
            context.SourceTestReviews.AddRange(ComplianceWorkData.GetData
                .Where(work => work is SourceTestReview)
                .Cast<SourceTestReview>());

        await context.SaveChangesAsync();

        if (context.Database.ProviderName == AppDbContext.SqlServerProvider)
        {
            await context.Database.ExecuteSqlRawAsync($"SET IDENTITY_INSERT {nameof(ComplianceWork)} OFF");
            await context.Database.CommitTransactionAsync();
        }
    }

    private static async Task SeedOfficeData(AppDbContext context)
    {
        if (await context.Offices.AnyAsync()) return;
        context.Offices.AddRange(OfficeData.GetData);
        await context.SaveChangesAsync();
    }

    private static async Task SeedIdentityData(AppDbContext context)
    {
        // Seed Users
        if (!await context.Users.AnyAsync())
            context.Users.AddRange(UserData.Users);

        // Seed Roles
        if (!await context.Roles.AnyAsync())
            context.Roles.AddRange(UserData.Roles);

        // Seed User Roles
        if (!await context.UserRoles.AnyAsync())
            context.UserRoles.AddRange(UserData.UserRoles);

        await context.SaveChangesAsync();
    }

    private static async Task SeedSbeapData(AppDbContext context)
    {
        await SeedActionItemTypeData(context);
        await SeedAgencyData(context);
        await SeedCustomerData(context);
        await SeedContactData(context);
        await SeedCaseworkData(context);
        await SeedActionItemData(context);
    }

    private static async Task SeedActionItemData(AppDbContext context)
    {
        if (await context.SbeapActionItems.AnyAsync()) return;
        context.SbeapActionItems.AddRange(ActionItemData.GetActionItems);
        await context.SaveChangesAsync();
    }

    private static async Task SeedActionItemTypeData(AppDbContext context)
    {
        if (await context.ActionItemTypes.AnyAsync()) return;
        context.ActionItemTypes.AddRange(ActionItemTypeData.GetActionItemTypes);
        await context.SaveChangesAsync();
    }

    private static async Task SeedAgencyData(AppDbContext context)
    {
        if (await context.SbeapAgencies.AnyAsync()) return;
        context.SbeapAgencies.AddRange(AgencyData.GetAgencies);
        await context.SaveChangesAsync();
    }

    private static async Task SeedCaseworkData(AppDbContext context)
    {
        if (await context.SbeapCases.AnyAsync()) return;
        context.SbeapCases.AddRange(CaseworkData.GetCases);
        await context.SaveChangesAsync();
    }

    private static async Task SeedContactData(AppDbContext context)
    {
        if (await context.SbeapContacts.AnyAsync()) return;

        if (context.Database.ProviderName == AppDbContext.SqlServerProvider)
        {
            await context.Database.BeginTransactionAsync();
            await context.Database.ExecuteSqlRawAsync($"SET IDENTITY_INSERT {nameof(PhoneNumber)} ON");
        }

        context.SbeapContacts.AddRange(ContactData.GetContacts);
        await context.SaveChangesAsync();

        if (context.Database.ProviderName == AppDbContext.SqlServerProvider)
        {
            await context.Database.ExecuteSqlRawAsync($"SET IDENTITY_INSERT {nameof(PhoneNumber)} OFF");
            await context.Database.CommitTransactionAsync();
        }
    }

    private static async Task SeedCustomerData(AppDbContext context)
    {
        if (await context.SbeapCustomers.AnyAsync()) return;
        context.SbeapCustomers.AddRange(CustomerData.GetCustomers);
        await context.SaveChangesAsync();
    }
}
