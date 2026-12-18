using AirWeb.AppServices.Core.AuthorizationServices;
using AirWeb.AppServices.Core.EntityServices.Staff;
using AirWeb.AppServices.Core.EntityServices.Staff.Dto;
using AirWeb.Domain.Core.AppRoles;
using AirWeb.Domain.Core.Entities;
using AirWeb.WebApp.Models;

namespace AirWeb.WebApp.Pages.Account;

[Authorize(Policy = nameof(Policies.ActiveUser))]
public class AccountIndexModel([FromServices] IStaffService staffService) : PageModel
{
    public StaffViewDto DisplayStaff { get; private set; } = null!;
    public string? OfficeName => DisplayStaff.Office?.Name;
    public UserPreferences Preferences { get; private set; } = null!;
    public IReadOnlyList<AppRole> Roles { get; private set; } = null!;

    public async Task<IActionResult> OnGetAsync()
    {
        DisplayStaff = await staffService.GetCurrentUserAsync();
        Preferences = await staffService.GetPreferencesAsync();
        Roles = await staffService.GetAppRolesAsync(DisplayStaff.Id);

        if (DisplayStaff.Office is null)
            TempData.AddDisplayMessage(DisplayMessage.AlertContext.Warning,
                message: "Your Office must be set. Select “Edit Profile” and choose an Office from the list.");

        return Page();
    }

    public async Task<IActionResult> OnPostThemeAsync(ThemePreference theme)
    {
        await staffService.UpdateThemePreferenceAsync(theme);
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostSnowAsync(string? enable)
    {
        await staffService.UpdateSnowPreferenceAsync(enable != null);
        return RedirectToPage();
    }
}
