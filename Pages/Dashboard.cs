using Microsoft.Playwright;
using GTLeap.Locators;

namespace GTLeap.Pages
{
    public sealed class DashboardPage
    {
        private readonly IPage _page;
        private readonly ILocator _userDropdown;
        private readonly ILocator _dashboardHeader;
        private readonly ILocator _adminMenu;
        private readonly ILocator _pimMenu;
        private readonly ILocator _leaveMenu;
        private readonly ILocator _timeMenu;
        private readonly ILocator _recruitmentMenu;
        private readonly ILocator _logoutLink;

        public DashboardPage(IPage page)
        {
            _page = page;
            _userDropdown = LocatorMap.UserDropdown(page);
            _dashboardHeader = LocatorMap.DashboardHeader(page);
            _adminMenu = LocatorMap.AdminMenu(page);
            _pimMenu = LocatorMap.PimMenu(page);
            _leaveMenu = LocatorMap.LeaveMenu(page);
            _timeMenu = LocatorMap.TimeMenu(page);
            _recruitmentMenu = LocatorMap.RecruitmentMenu(page);
            _logoutLink = LocatorMap.LogoutLink(page);
        }

        public async Task WaitForDashboardToLoad()
        {
            await _dashboardHeader.WaitForAsync(new LocatorWaitForOptions
            {
                State = WaitForSelectorState.Visible
            });
        }

        public Task<bool> IsDashboardDisplayed()
        {
            return _dashboardHeader.IsVisibleAsync();
        }

        public async Task<string> GetLoggedInUsername()
        {
            return (await _userDropdown.InnerTextAsync()).Trim();
        }

        public async Task NavigateToAdmin()
        {
            await _adminMenu.ClickAsync();
        }

        public async Task NavigateToPIM()
        {
            await _pimMenu.ClickAsync();
        }

        public async Task NavigateToLeave()
        {
            await _leaveMenu.ClickAsync();
        }

        public async Task NavigateToTime()
        {
            await _timeMenu.ClickAsync();
        }

        public async Task NavigateToRecruitment()
        {
            await _recruitmentMenu.ClickAsync();
        }

        public async Task Logout()
        {
            await _userDropdown.ClickAsync();
            await _logoutLink.ClickAsync();
        }
    }
}