using Microsoft.Playwright;
using GTLeap.Locators;

namespace GTLeap.Pages
{
    public sealed class DashboardPage : BasePage
    {
        private ILocator UserDropdown => Page.Locator(DashboardLocators.UserDropdown);
        private ILocator DashboardHeader => Page.Locator(DashboardLocators.DashboardHeader);
        private ILocator AdminMenu => Page.Locator(DashboardLocators.AdminMenu);
        private ILocator PimMenu => Page.Locator(DashboardLocators.PimMenu);
        private ILocator LeaveMenu => Page.Locator(DashboardLocators.LeaveMenu);
        private ILocator TimeMenu => Page.Locator(DashboardLocators.TimeMenu);
        private ILocator RecruitmentMenu => Page.Locator(DashboardLocators.RecruitmentMenu);
        private ILocator UserMenu => Page.Locator(DashboardLocators.UserMenu);
        private ILocator LogoutLink => Page.Locator(DashboardLocators.LogoutLink);

        public DashboardPage(IPage page)
            : base(page)
        {
        }

        public async Task WaitForDashboardToLoadAsync()
        {
            await DashboardHeader.WaitForAsync();
        }

        public Task<bool> IsDashboardDisplayedAsync()
        {
            return DashboardHeader.IsVisibleAsync();
        }

        public async Task<string> GetLoggedInUsernameAsync()
        {
            return (await UserDropdown.InnerTextAsync()).Trim();
        }

        public async Task<AdminPage> NavigateToAdminAsync()
        {
            var navigation = WaitForUrlAsync(AdminLocators.PageUrl, WaitUntilState.Commit);
            await AdminMenu.ClickAsync();
            await navigation;

            var adminPage = new AdminPage(Page);
            await adminPage.WaitForAdminToLoadAsync();
            return adminPage;
        }

        public async Task<PIMPage> NavigateToPIMAsync()
        {
            await NavigateToModuleAsync(PimMenu);
            return new PIMPage(Page);
        }

        public async Task<LeavePage> NavigateToLeaveAsync()
        {
            await NavigateToModuleAsync(LeaveMenu);
            return new LeavePage(Page);
        }

        public async Task<TimePage> NavigateToTimeAsync()
        {
            await NavigateToModuleAsync(TimeMenu);
            return new TimePage(Page);
        }

        public async Task<RecruitmentPage> NavigateToRecruitmentAsync()
        {
            await NavigateToModuleAsync(RecruitmentMenu);
            return new RecruitmentPage(Page);
        }

        private async Task NavigateToModuleAsync(ILocator menu)
        {
            await ClickAndWaitForNavigationAsync(menu);
        }

        public async Task LogoutAsync()
        {
            await ClickAsync(UserMenu);
            await ClickAsync(LogoutLink);
            await WaitForUrlAsync("**/auth/login");
        }

        public Task WaitForDashboardToLoad() => WaitForDashboardToLoadAsync();
        public Task<bool> IsDashboardDisplayed() => IsDashboardDisplayedAsync();
        public Task<string> GetLoggedInUsername() => GetLoggedInUsernameAsync();
        public Task<AdminPage> NavigateToAdmin() => NavigateToAdminAsync();
        public Task<PIMPage> NavigateToPIM() => NavigateToPIMAsync();
        public Task<LeavePage> NavigateToLeave() => NavigateToLeaveAsync();
        public Task<TimePage> NavigateToTime() => NavigateToTimeAsync();
        public Task<RecruitmentPage> NavigateToRecruitment() => NavigateToRecruitmentAsync();
        public Task Logout() => LogoutAsync();
    }
}