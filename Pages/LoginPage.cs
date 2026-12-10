using Microsoft.Playwright;
using GTLeap.Locators;
using GTLeap.Utils;

namespace GTLeap.Pages;

public sealed class LoginPage : BasePage
{
    private readonly ConfigReader _config;

    public LoginPage(IPage page, ConfigReader config)
        : base(page)
    {
        _config = config;
    }

    private ILocator UsernameInput => Page.Locator(LoginLocators.UsernameInput);
    private ILocator PasswordInput => Page.Locator(LoginLocators.PasswordInput);
    private ILocator LoginButton => Page.Locator(LoginLocators.LoginButton);
    private ILocator LoginErrorMessage => Page.Locator(LoginLocators.LoginErrorMessage);

    public async Task NavigateToApplicationAsync()
    {
        await Page.GotoAsync(_config.BaseUrl, new PageGotoOptions
        {
            WaitUntil = WaitUntilState.DOMContentLoaded
        });
    }

    public async Task EnterCredentialsAsync(string username, string password)
    {
        await FillAsync(UsernameInput, username);
        await FillAsync(PasswordInput, password);
    }

    public async Task<DashboardPage> LoginAsync()
    {
        await EnterCredentialsAsync(_config.Username, _config.Password);

        var enteredUsername = await UsernameInput.InputValueAsync();
        var enteredPassword = await PasswordInput.InputValueAsync();

        if (!string.Equals(enteredUsername, _config.Username, StringComparison.Ordinal))
        {
            throw new InvalidOperationException("The configured username was not entered into the login form.");
        }

        if (string.IsNullOrEmpty(enteredPassword))
        {
            throw new InvalidOperationException("The configured password was not entered into the login form.");
        }

        if (!await LoginButton.IsEnabledAsync())
        {
            throw new InvalidOperationException("The OrangeHRM login button is not enabled.");
        }

        await ClickAsync(LoginButton);

        try
        {
            await Page.WaitForURLAsync(
                "**/web/index.php/dashboard/index",
                new PageWaitForURLOptions
                {
                    WaitUntil = WaitUntilState.DOMContentLoaded,
                    Timeout = 30000
                });
        }
        catch (TimeoutException exception)
        {
            var loginError = await GetLoginErrorAsync();

            throw new InvalidOperationException(
                $"OrangeHRM login did not navigate to the dashboard. " +
                $"Current URL: {Page.Url}. " +
                $"Login error: {loginError ?? "not displayed"}.",
                exception);
        }

        var dashboard = new DashboardPage(Page);
        await dashboard.WaitForDashboardToLoadAsync();
        return dashboard;
    }

    public Task<bool> IsLoginErrorDisplayedAsync() => LoginErrorMessage.IsVisibleAsync();

    private async Task<string?> GetLoginErrorAsync()
    {
        if (!await LoginErrorMessage.IsVisibleAsync())
        {
            return null;
        }

        return (await LoginErrorMessage.InnerTextAsync()).Trim();
    }

    public Task NavigateToApplication() => NavigateToApplicationAsync();
    public Task EnterCredentials(string username, string password) => EnterCredentialsAsync(username, password);
    public Task<DashboardPage> ClickLogin() => LoginAsync();
}