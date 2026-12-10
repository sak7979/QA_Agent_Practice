using GTLeap.Pages;
using NUnit.Framework;
using Reqnroll;

namespace GTLeap.StepDefinitions;

[Binding]
public sealed class LoginSteps
{
    private readonly LoginPage _loginPage;
    private readonly DashboardPage _dashboardPage;
    private AdminPage? _adminPage;

    public LoginSteps(LoginPage loginPage, DashboardPage dashboardPage)
    {
        _loginPage = loginPage;
        _dashboardPage = dashboardPage;
    }

    [Given("the user opens the OrangeHRM login page")]
    public Task GivenTheUserOpensTheLoginPageAsync() =>
        _loginPage.NavigateToApplicationAsync();

    [When("the user signs in with valid credentials")]
    public async Task WhenTheUserSignsInWithValidCredentialsAsync()
    {
        await _loginPage.LoginAsync();
    }

    [Then("the dashboard is displayed")]
    public async Task ThenTheDashboardIsDisplayedAsync()
    {
        await _dashboardPage.WaitForDashboardToLoadAsync();
        Assert.That(await _dashboardPage.IsDashboardDisplayedAsync(), Is.True);
    }

    [Given("the user logs into OrangeHRM")]
    public async Task GivenTheUserLogsIntoOrangeHrAsync()
    {
        await _loginPage.NavigateToApplicationAsync();
        await _loginPage.LoginAsync();
    }

    [When("the user navigates to Admin module")]
    public async Task WhenTheUserNavigatesToAdminModuleAsync()
    {
        _adminPage = await _dashboardPage.NavigateToAdminAsync();
    }

    [Then("the Admin page should be displayed")]
    public async Task ThenTheAdminPageShouldBeDisplayedAsync()
    {
        Assert.That(_adminPage, Is.Not.Null);
        await _adminPage!.WaitForAdminToLoadAsync();
        Assert.That(await _adminPage.IsDisplayedAsync(), Is.True);
    }
}
