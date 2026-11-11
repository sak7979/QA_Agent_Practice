using demosite.Base;
using GTLeap.Pages;
using NUnit.Framework;
using Reqnroll;

namespace GTLeap.Tests;

[Binding]
public class Login
{
    private readonly LoginPage _loginPage;
    private readonly DashboardPage _dashboardPage;

    public Login()
    {
        _loginPage = new LoginPage(Baseclass.page);
        _dashboardPage = new DashboardPage(Baseclass.page);
    }

    [Given("User launches the application")]
    public async Task GivenUserLaunchesTheApplication()
    {
        await _loginPage.NavigateToApplication();
    }

    [When("User enters valid credentials")]
    public async Task WhenUserEntersValidCredentials()
    {
        await _loginPage.EnterCredentials(
            "Admin",
            "admin123");

        await _loginPage.ClickLogin();
    }

    [Then("User should land on dashboard page")]
    public async Task ThenUserShouldLandOnDashboardPage()
    {
        await _dashboardPage.WaitForDashboardToLoad();

        Assert.That(
            await _dashboardPage.IsDashboardDisplayed(),
            Is.True,
            "The Dashboard heading should be visible after login.");
    }

    [Then("User should see a My Actions")]
    public async Task ThenUserShouldSeeAMyActions()
    {
        await Baseclass.page
            .Locator("text=My Actions")
            .WaitForAsync();

        Assert.Pass();
    }
}