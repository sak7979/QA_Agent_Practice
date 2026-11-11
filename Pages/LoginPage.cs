using Microsoft.Playwright;
using GTLeap.Locators;

namespace GTLeap.Pages
{
    public class LoginPage
    {
        private readonly IPage _page;

        public LoginPage(IPage page)
        {
            _page = page;
        }

        private ILocator UserName =>
             LocatorMap.UsernameInput(_page);

        private ILocator Password =>
             LocatorMap.PasswordInput(_page);

        private ILocator LoginButton =>
             LocatorMap.LoginButton(_page);

        public async Task NavigateToApplication()
        {
            await _page.GotoAsync(
                "https://opensource-demo.orangehrmlive.com/");
        }

        public async Task EnterCredentials(
            string username,
            string password)
        {
            await UserName.FillAsync(username);
            await Password.FillAsync(password);
        }

        public async Task ClickLogin()
        {
            await LoginButton.ClickAsync();
        }
    }
}