namespace GTLeap.Locators;

public static class DashboardLocators
{
    public const string UserDropdown = "p.oxd-userdropdown-name";
    public const string DashboardHeader = "h6.oxd-topbar-header-breadcrumb-module";
    public const string AdminMenu = "a[href*='/admin/viewAdminModule']";
    public const string PimMenu = "a:has-text('PIM')";
    public const string LeaveMenu = "a:has-text('Leave')";
    public const string TimeMenu = "a:has-text('Time')";
    public const string RecruitmentMenu = "a:has-text('Recruitment')";
    public const string UserMenu = ".oxd-userdropdown-tab";
    public const string LogoutLink = "a:has-text('Logout')";
}
