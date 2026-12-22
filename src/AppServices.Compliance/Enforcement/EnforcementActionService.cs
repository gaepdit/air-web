using AirWeb.AppServices.Compliance.AppNotifications;
using AirWeb.AppServices.Compliance.Enforcement.EnforcementActionCommand;
using AirWeb.AppServices.Compliance.Enforcement.EnforcementActionQuery;
using AirWeb.AppServices.Core.AppNotifications;
using AirWeb.AppServices.Core.CommonDtos;
using AirWeb.AppServices.Core.EntityServices.Users;
using AirWeb.Domain.Compliance.AppRoles;
using AirWeb.Domain.Compliance.DataExchange;
using AirWeb.Domain.Compliance.EnforcementEntities.CaseFiles;
using AirWeb.Domain.Compliance.EnforcementEntities.EnforcementActions;
using AirWeb.Domain.Compliance.EnforcementEntities.EnforcementActions.ActionProperties;
using AutoMapper;
using GaEpd.AppLibrary.GuardClauses;
using GaEpd.AppLibrary.Pagination;
using Microsoft.Extensions.Logging;
using ZLogger;

namespace AirWeb.AppServices.Compliance.Enforcement;

#pragma warning disable S107 // Methods should not have too many parameters
public sealed class EnforcementActionService(
    IEnforcementActionManager actionManager,
    IEnforcementActionRepository actionRepository,
    ICaseFileRepository caseFileRepository,
    ICaseFileManager caseFileManager,
    IMapper mapper,
    IUserService userService,
    ILogger<EnforcementActionService> logger,
    IAppNotificationService appNotificationService)
    : IEnforcementActionService
#pragma warning restore S107
{
    public async Task<Guid> CreateAsync(int caseFileId, EnforcementActionCreateDto resource,
        CancellationToken token = default)
    {
        var currentUser = await userService.GetCurrentUserAsync().ConfigureAwait(false);
        var caseFile = await caseFileRepository.GetAsync(caseFileId, token: token).ConfigureAwait(false);
        var enforcementAction = actionManager.Create(caseFile, resource.ActionType, currentUser);

        enforcementAction.Notes = resource.Notes;

        if (enforcementAction is IResponseRequested responseRequestedAction)
            responseRequestedAction.ResponseRequested = resource.ResponseRequested;

        await actionRepository.InsertAsync(enforcementAction, token: token).ConfigureAwait(false);

        await appNotificationService
            .SendNotificationAsync(EnforcementTemplate.EnforcementActionAdded, caseFile.ResponsibleStaff, token,
                caseFileId, currentUser?.FullName).ConfigureAwait(false);

        return enforcementAction.Id;
    }

    public async Task<Guid> CreateAsync(int caseFileId, ConsentOrderCommandDto resource,
        CancellationToken token = default)
    {
        var currentUser = await userService.GetCurrentUserAsync().ConfigureAwait(false);
        var caseFile = await caseFileRepository.GetAsync(caseFileId, token: token).ConfigureAwait(false);
        var enforcementAction = actionManager.Create(caseFile, EnforcementActionType.ConsentOrder, currentUser);

        mapper.Map(resource, enforcementAction);

        await actionRepository.InsertAsync(enforcementAction, token: token).ConfigureAwait(false);

        await appNotificationService
            .SendNotificationAsync(EnforcementTemplate.EnforcementActionAdded, caseFile.ResponsibleStaff, token,
                caseFileId, currentUser?.FullName).ConfigureAwait(false);

        return enforcementAction.Id;
    }

    public async Task<Guid> CreateAsync(int caseFileId, AdministrativeOrderCommandDto resource,
        CancellationToken token = default)
    {
        var currentUser = await userService.GetCurrentUserAsync().ConfigureAwait(false);
        var caseFile = await caseFileRepository.GetAsync(caseFileId, token: token).ConfigureAwait(false);
        var enforcementAction = actionManager.Create(caseFile, EnforcementActionType.AdministrativeOrder, currentUser);

        mapper.Map(resource, enforcementAction);

        await actionRepository.InsertAsync(enforcementAction, token: token).ConfigureAwait(false);

        await appNotificationService
            .SendNotificationAsync(EnforcementTemplate.EnforcementActionAdded, caseFile.ResponsibleStaff, token,
                caseFileId, currentUser?.FullName).ConfigureAwait(false);

        return enforcementAction.Id;
    }

    public async Task<IActionViewDto?> FindAsync(Guid id, CancellationToken token = default) =>
        await GetEnforcementActionType(id, token).ConfigureAwait(false) switch
        {
            null => null,
            EnforcementActionType.AdministrativeOrder => await actionRepository
                .FindAsync<AoViewDto, AdministrativeOrder>(id, mapper, token).ConfigureAwait(false),
            EnforcementActionType.ConsentOrder => await actionRepository
                .FindAsync<CoViewDto, ConsentOrder>(id, mapper, token).ConfigureAwait(false),
            EnforcementActionType.InformationalLetter => await actionRepository
                .FindAsync<ResponseRequestedViewDto, InformationalLetter>(id, mapper, token).ConfigureAwait(false),
            EnforcementActionType.LetterOfNoncompliance => await actionRepository
                .FindAsync<LonViewDto, LetterOfNoncompliance>(id, mapper, token).ConfigureAwait(false),
            EnforcementActionType.NoFurtherActionLetter => await actionRepository
                .FindAsync<ActionViewDto, NoFurtherActionLetter>(id, mapper, token).ConfigureAwait(false),
            EnforcementActionType.NoticeOfViolation => await actionRepository
                .FindAsync<NovViewDto, NoticeOfViolation>(id, mapper, token).ConfigureAwait(false),
            EnforcementActionType.NovNfaLetter => await actionRepository
                .FindAsync<NovViewDto, NovNfaLetter>(id, mapper, token).ConfigureAwait(false),
            EnforcementActionType.ProposedConsentOrder => await actionRepository
                .FindAsync<ProposedCoViewDto, ProposedConsentOrder>(id, mapper, token).ConfigureAwait(false),
            _ => throw new InvalidOperationException("Unknown enforcement action type"),
        };

    public async Task<EnforcementActionType?> GetEnforcementActionType(Guid id, CancellationToken token = default) =>
        (await actionRepository.FindAsync<ActionTypeDto>(id, mapper, token).ConfigureAwait(false))?.ActionType;

    public async Task<CoViewDto?> FindConsentOrderAsync(Guid id, CancellationToken token = default)
    {
        var coViewDto = await actionRepository.FindAsync<CoViewDto, ConsentOrder>(id, mapper, token)
            .ConfigureAwait(false);
        coViewDto?.StipulatedPenalties.RemoveAll(p => p.IsDeleted);
        return coViewDto;
    }

    public async Task<int> LookUpEpaIdAsync(EpaActivityId epaId, CancellationToken token = default) =>
        (await actionRepository.FindDxActionEnforcementAsync(
                dx => dx.FacilityId == epaId.FacilityId && dx.ActionNumber == epaId.ActionNumber, token)
            .ConfigureAwait(false))?.CaseFile.Id ?? 0;

    public async Task UpdateAsync(Guid id, EnforcementActionEditDto resource, CancellationToken token = default)
    {
        var entity = await actionRepository
            .GetAsync(id, includeProperties: [nameof(EnforcementAction.CaseFile), nameof(EnforcementAction.Reviews)],
                token: token).ConfigureAwait(false);

        // Don't allow issued date to be changed from null to not-null or vice versa.
        if (entity.IssueDate.HasValue && resource.IssueDate.HasValue)
            entity.IssueDate = resource.IssueDate;

        entity.Notes = resource.Notes;

        if (entity is IResponseRequested responseRequested)
            responseRequested.ResponseRequested = resource.ResponseRequested;

        if (entity is IResponse response)
        {
            // Only save response data if the EA has been issued.
            if (entity.IsIssued && resource.IsResponseReceived)
            {
                response.ResponseReceived = resource.ResponseReceived;
                response.ResponseComment = resource.ResponseComment;
            }
            else
            {
                response.ResponseReceived = null;
                response.ResponseComment = null;
            }
        }

        await FinishUpdateAsync(entity, token).ConfigureAwait(false);
    }

    public async Task UpdateAsync(Guid id, LetterOfNoncomplianceEditDto resource, CancellationToken token = default)
    {
        var entity = (LetterOfNoncompliance)await actionRepository
            .GetAsync(id, includeProperties: [nameof(EnforcementAction.CaseFile), nameof(EnforcementAction.Reviews)],
                token: token).ConfigureAwait(false);

        // Don't allow issued date to be changed from null to not-null or vice versa.
        if (entity.IssueDate.HasValue && resource.IssueDate.HasValue)
            entity.IssueDate = resource.IssueDate;

        mapper.Map(resource, entity);

        // Only save response data if the LON has been issued.
        if (entity.IsIssued && resource.IsResponseReceived)
        {
            entity.ResponseReceived = resource.ResponseReceived;
            entity.ResponseComment = resource.ResponseComment;
        }
        else
        {
            entity.ResponseReceived = null;
            entity.ResponseComment = null;
        }

        await FinishUpdateAsync(entity, token).ConfigureAwait(false);
    }

    public async Task UpdateAsync(Guid id, ConsentOrderCommandDto resource, CancellationToken token = default)
    {
        var entity = (ConsentOrder)await actionRepository
            .GetAsync(id, includeProperties: [nameof(EnforcementAction.CaseFile), nameof(EnforcementAction.Reviews)],
                token: token).ConfigureAwait(false);

        // Don't allow issued date to be changed from null to not-null or vice versa.
        if (entity.IsIssued) resource.IssueDate ??= entity.IssueDate;
        else resource.IssueDate = null;

        mapper.Map(resource, entity);
        await FinishUpdateAsync(entity, token).ConfigureAwait(false);
    }

    public async Task UpdateAsync(Guid id, AdministrativeOrderCommandDto resource, CancellationToken token = default)
    {
        var entity = (AdministrativeOrder)await actionRepository
            .GetAsync(id, includeProperties: [nameof(EnforcementAction.CaseFile), nameof(EnforcementAction.Reviews)],
                token: token).ConfigureAwait(false);

        // Don't allow issued date to be changed from null to not-null or vice versa.
        if (entity.IsIssued) resource.IssueDate ??= entity.IssueDate;
        else resource.IssueDate = null;

        mapper.Map(resource, entity);
        await FinishUpdateAsync(entity, token).ConfigureAwait(false);
    }

    private async Task FinishUpdateAsync(EnforcementAction entity, CancellationToken token)
    {
        await actionManager.UpdateStatusAsync(entity,
            await userService.GetCurrentUserAsync().ConfigureAwait(false)).ConfigureAwait(false);
        await actionRepository.UpdateAsync(entity, token: token).ConfigureAwait(false);
    }

    public async Task AddResponse(Guid id, EnforcementActionAddResponseDto resource, CancellationToken token = default)
    {
        var currentUser = await userService.GetCurrentUserAsync().ConfigureAwait(false);
        var enforcementAction = await actionRepository.GetAsync(id, token: token).ConfigureAwait(false);
        actionManager.AddResponse(enforcementAction, resource.Date, resource.Comment, currentUser);
        await actionRepository.UpdateAsync(enforcementAction, token: token).ConfigureAwait(false);
    }

    public async Task<bool> IssueAsync(Guid id, MaxDateAndBooleanDto resource, CancellationToken token = default)
    {
        var currentUser = await userService.GetCurrentUserAsync().ConfigureAwait(false);
        var action = await actionRepository.GetAsync(id,
            includeProperties:
            [
                nameof(EnforcementAction.CaseFile),
                $"{nameof(CaseFile)}.{nameof(CaseFile.ComplianceEvents)}",
            ],
            token: token).ConfigureAwait(false);

        var caseFileClosed = await actionManager.IssueAsync(action, resource.Date, currentUser, resource.Option)
            .ConfigureAwait(false);
        await actionRepository.UpdateAsync(action, token: token).ConfigureAwait(false);

        if (caseFileClosed)
            await appNotificationService
                .SendNotificationAsync(EnforcementTemplate.EnforcementClosed, action.CaseFile.ResponsibleStaff, token,
                    action.CaseFile.Id, currentUser?.FullName).ConfigureAwait(false);

        return caseFileClosed;
    }

    public async Task CancelAsync(Guid id, CancellationToken token)
    {
        var currentUser = await userService.GetCurrentUserAsync().ConfigureAwait(false);
        var enforcementAction = await actionRepository.GetAsync(id,
            includeProperties: [nameof(EnforcementAction.CaseFile)], token: token).ConfigureAwait(false);
        actionManager.Cancel(enforcementAction, currentUser);
        await actionRepository.UpdateAsync(enforcementAction, token: token).ConfigureAwait(false);
    }

    public async Task ExecuteOrderAsync(Guid id, MaxDateOnlyDto resource, CancellationToken token)
    {
        var currentUser = await userService.GetCurrentUserAsync().ConfigureAwait(false);
        var enforcementAction = await actionRepository
            .GetAsync(id, includeProperties: [nameof(EnforcementAction.CaseFile)], token: token).ConfigureAwait(false);
        actionManager.ExecuteOrder((IFormalEnforcementAction)enforcementAction, resource.Date, currentUser);
        await actionRepository.UpdateAsync(enforcementAction, token: token).ConfigureAwait(false);
    }

    public async Task AppealOrderAsync(Guid id, MaxDateOnlyDto resource, CancellationToken token)
    {
        var currentUser = await userService.GetCurrentUserAsync().ConfigureAwait(false);
        var enforcementAction = await actionRepository
            .GetAsync(id, includeProperties: [nameof(EnforcementAction.CaseFile)], token: token).ConfigureAwait(false);
        actionManager.AppealOrder((AdministrativeOrder)enforcementAction, resource.Date, currentUser);
        await actionRepository.UpdateAsync(enforcementAction, token: token).ConfigureAwait(false);
    }

    public async Task<bool> ResolveAsync(Guid id, MaxDateAndBooleanDto resource, CancellationToken token)
    {
        var currentUser = await userService.GetCurrentUserAsync().ConfigureAwait(false);
        var action = await actionRepository.GetAsync(id,
            includeProperties: [nameof(EnforcementAction.CaseFile)],
            token: token).ConfigureAwait(false);

        var caseFileClosed = actionManager.Resolve(action, resource.Date, currentUser, resource.Option);
        await actionRepository.UpdateAsync(action, token: token).ConfigureAwait(false);

        if (caseFileClosed)
            await appNotificationService
                .SendNotificationAsync(EnforcementTemplate.EnforcementClosed, action.CaseFile.ResponsibleStaff, token,
                    action.CaseFile.Id, currentUser?.FullName).ConfigureAwait(false);

        return caseFileClosed;
    }

    public async Task DeleteAsync(Guid id, int caseFileId, CancellationToken token)
    {
        var currentUser = await userService.GetCurrentUserAsync().ConfigureAwait(false);
        var enforcementAction = await actionRepository.GetAsync(id, token: token).ConfigureAwait(false);
        var caseFile = await caseFileRepository.GetAsync(caseFileId, token: token).ConfigureAwait(false);
        actionManager.Delete(enforcementAction, caseFile, currentUser);
        await actionRepository.UpdateAsync(enforcementAction, token: token).ConfigureAwait(false);

        await appNotificationService
            .SendNotificationAsync(EnforcementTemplate.EnforcementActionDeleted, caseFile.ResponsibleStaff, token,
                caseFileId, currentUser?.FullName).ConfigureAwait(false);
    }

    public async Task AddStipulatedPenalty(Guid id, StipulatedPenaltyAddDto resource, CancellationToken token)
    {
        Guard.NotNull(resource.ReceivedDate);
        var currentUser = await userService.GetCurrentUserAsync().ConfigureAwait(false);
        var consentOrder = (ConsentOrder)await actionRepository.GetAsync(id, token: token).ConfigureAwait(false);
        var penalty = actionManager.AddStipulatedPenalty(consentOrder, resource.Amount, resource.ReceivedDate.Value,
            currentUser);
        penalty.Notes = resource.Notes;
        await actionRepository.UpdateAsync(consentOrder, token: token).ConfigureAwait(false);
    }

    public async Task DeletedStipulatedPenalty(Guid id, Guid stipulatedPenaltyId, CancellationToken token)
    {
        var currentUser = await userService.GetCurrentUserAsync().ConfigureAwait(false);
        var consentOrder = (ConsentOrder)await actionRepository
            .GetAsync(id, [nameof(ConsentOrder.StipulatedPenalties)], token: token).ConfigureAwait(false);
        var penalty = consentOrder.StipulatedPenalties.SingleOrDefault(penalty => penalty.Id == stipulatedPenaltyId);
        if (penalty == null) return;
        actionManager.DeleteStipulatedPenalty(penalty, currentUser);
        await actionRepository.UpdateAsync(consentOrder, token: token).ConfigureAwait(false);
    }

    public async Task RequestReviewAsync(Guid id, EnforcementActionRequestReviewDto resource, CancellationToken token)
    {
        var action = await actionRepository.GetAsync(id, [nameof(EnforcementAction.CaseFile)], token: token)
            .ConfigureAwait(false);
        var reviewer = await userService.GetUserAsync(resource.RequestedOfId!).ConfigureAwait(false);
        if (!await userService
                .IsInRoleAsync(reviewer, ComplianceRole.EnforcementReviewer, ComplianceRole.ComplianceManager)
                .ConfigureAwait(false))
        {
            logger.ZLogError(
                $"User {reviewer.Id:@UserId} does not have the Enforcement Manager role and cannot review action {action.Id:@ActionId}.");
            return;
        }

        var currentUser = await userService.GetCurrentUserAsync().ConfigureAwait(false);
        actionManager.RequestReview(action, reviewer, resource.RequestedDate, currentUser!);
        await actionRepository.UpdateAsync(action, token: token).ConfigureAwait(false);

        await appNotificationService
            .SendNotificationAsync(EnforcementTemplate.EnforcementActionReviewRequested, reviewer, token,
                action.CaseFile.Id, currentUser?.FullName).ConfigureAwait(false);
    }

    public async Task SubmitReviewAsync(Guid id, EnforcementActionSubmitReviewDto resource, CancellationToken token)
    {
        var currentUser = await userService.GetCurrentUserAsync().ConfigureAwait(false);
        var action = await actionRepository
            .GetAsync(id,
                includeProperties:
                [
                    nameof(EnforcementAction.Reviews),
                    nameof(EnforcementAction.CaseFile),
                    nameof(EnforcementAction.CurrentReviewer),
                ],
                token: token).ConfigureAwait(false);

        var nextReviewer = resource is { Result: ReviewResult.Forwarded, RequestedOfId: not null }
            ? await userService.FindUserAsync(resource.RequestedOfId).ConfigureAwait(false)
            : null;

        actionManager.SubmitReview(action, resource.Result!.Value, resource.Notes, reviewer: currentUser!,
            nextReviewer, resource.RequestedDate);
        await actionRepository.UpdateAsync(action, token: token).ConfigureAwait(false);

        await appNotificationService.SendNotificationAsync(EnforcementTemplate.EnforcementActionReviewCompleted,
            action.CaseFile.ResponsibleStaff, token,
            action.CaseFile.Id, currentUser?.FullName).ConfigureAwait(false);

        if (nextReviewer is not null)
            await appNotificationService.SendNotificationAsync(EnforcementTemplate.EnforcementActionReviewRequested,
                nextReviewer, token,
                action.CaseFile.Id, currentUser?.FullName).ConfigureAwait(false);
    }

    public async Task<IPaginatedResult<ActionViewDto>> GetReviewRequestsAsync(string userId, PaginatedRequest paging,
        CancellationToken token = default)
    {
        var count = await actionRepository.CountAsync(action =>
                !action.IsDeleted && action.CurrentReviewer != null && action.CurrentReviewer.Id.Equals(userId), token)
            .ConfigureAwait(false);

        var list = count > 0
            ? await actionRepository.GetPagedListAsync<ActionViewDto>(action =>
                    !action.IsDeleted && action.CurrentReviewer != null && action.CurrentReviewer.Id.Equals(userId),
                paging, mapper, token).ConfigureAwait(false)
            : [];

        return new PaginatedResult<ActionViewDto>(list, count, paging);
    }

    #region IDisposable,  IAsyncDisposable

    public void Dispose()
    {
        actionRepository.Dispose();
        caseFileRepository.Dispose();
        caseFileManager.Dispose();
        userService.Dispose();
    }

    public async ValueTask DisposeAsync()
    {
        await actionRepository.DisposeAsync().ConfigureAwait(false);
        await caseFileRepository.DisposeAsync().ConfigureAwait(false);
        await caseFileManager.DisposeAsync().ConfigureAwait(false);
        userService.Dispose();
    }

    #endregion
}
