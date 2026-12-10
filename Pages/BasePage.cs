using Microsoft.Playwright;

namespace GTLeap.Pages;

public abstract class BasePage
{
    protected BasePage(IPage page)
    {
        Page = page ?? throw new ArgumentNullException(nameof(page));
    }

    protected IPage Page { get; }

    protected Task ClickAsync(ILocator locator) => locator.ClickAsync();

    protected Task FillAsync(ILocator locator, string value) => locator.FillAsync(value);

    protected Task WaitForVisibleAsync(ILocator locator) =>
        locator.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible
        });

    protected async Task<string> GetTextAsync(ILocator locator)
    {
        await WaitForVisibleAsync(locator);
        return (await locator.InnerTextAsync()).Trim();
    }

    protected Task WaitForPageLoadAsync() =>
        Page.WaitForLoadStateAsync(LoadState.DOMContentLoaded);

    protected async Task ClickAndWaitForNavigationAsync(ILocator locator)
    {
        await ClickAsync(locator);
        await WaitForPageLoadAsync();
    }

    protected Task WaitForUrlAsync(
        string urlPattern,
        WaitUntilState waitUntil = WaitUntilState.DOMContentLoaded) =>
        Page.WaitForURLAsync(urlPattern, new PageWaitForURLOptions
        {
            WaitUntil = waitUntil
        });
}
