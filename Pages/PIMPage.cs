using Microsoft.Playwright;
using GTLeap.Locators;

namespace GTLeap.Pages;

public sealed class PIMPage : BasePage
{
    private ILocator PageHeader => Page.Locator(PIMLocators.PageHeader);

    public PIMPage(IPage page) : base(page)
    {
    }

    public Task<bool> IsDisplayedAsync() => PageHeader.IsVisibleAsync();
}
