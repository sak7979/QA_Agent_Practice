using Microsoft.Playwright;

namespace GTLeap.Locators;

public static class LocatorMap
{
    public static ILocator UsernameInput(IPage page) =>
        page.Locator("input[name='username']");

    public static ILocator PasswordInput(IPage page) =>
        page.Locator("input[name='password']");

    public static ILocator LoginButton(IPage page) =>
        page.Locator("button[type='submit']");

    public static ILocator UserDropdown(IPage page) =>
        page.Locator("p.oxd-userdropdown-name");

    public static ILocator DashboardHeader(IPage page) =>
        page.GetByRole(AriaRole.Heading, new() { Name = "Dashboard" });

    public static ILocator AdminMenu(IPage page) =>
        page.GetByRole(AriaRole.Link, new() { Name = "Admin", Exact = true });

    public static ILocator PimMenu(IPage page) =>
        page.GetByRole(AriaRole.Link, new() { Name = "PIM", Exact = true });

    public static ILocator LeaveMenu(IPage page) =>
        page.GetByRole(AriaRole.Link, new() { Name = "Leave", Exact = true });

    public static ILocator TimeMenu(IPage page) =>
        page.GetByRole(AriaRole.Link, new() { Name = "Time", Exact = true });

    public static ILocator RecruitmentMenu(IPage page) =>
        page.GetByRole(AriaRole.Link, new() { Name = "Recruitment", Exact = true });

    public static ILocator LogoutLink(IPage page) =>
        page.GetByRole(AriaRole.Link, new() { Name = "Logout", Exact = true });
}
