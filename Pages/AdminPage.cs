using Microsoft.Playwright;
using GTLeap.Locators;

namespace GTLeap.Pages;

public sealed class AdminPage : BasePage
{
    private ILocator PageHeader => Page.Locator(AdminLocators.PageHeader);

    public AdminPage(IPage page) : base(page)
    {
    }

    public async Task WaitForAdminToLoadAsync()
    {
        await WaitForUrlAsync(AdminLocators.PageUrl, WaitUntilState.Commit);
        await WaitForVisibleAsync(PageHeader);
    }

    public async Task<bool> IsDisplayedAsync()
    {
        return await PageHeader.IsVisibleAsync();
    }
}