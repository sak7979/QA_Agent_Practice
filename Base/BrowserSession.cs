using GTLeap.Utils;
using Microsoft.Playwright;

namespace GTLeap.Base;

public sealed class BrowserSession : IAsyncDisposable
{
    private readonly ConfigReader _config;
    private IPlaywright? _playwright;
    private IBrowser? _browser;
    private bool _tracingStarted;

    public BrowserSession(ConfigReader config)
    {
        _config = config;
    }

    public IBrowserContext Context { get; private set; } = null!;
    public IPage Page { get; private set; } = null!;

    public async Task StartAsync()
    {
        _playwright = await Microsoft.Playwright.Playwright.CreateAsync();
        var browserType = GetBrowserType(_playwright, _config.Browser);

        _browser = await browserType.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = _config.Headless,
            SlowMo = _config.SlowMo
        });

        Context = await _browser.NewContextAsync();
        await Context.Tracing.StartAsync(new TracingStartOptions
        {
            Screenshots = true,
            Snapshots = true,
            Sources = true
        });
        _tracingStarted = true;
        Page = await Context.NewPageAsync();
    }

    public async Task SaveTraceAsync(string path)
    {
        if (!_tracingStarted)
        {
            return;
        }

        await Context.Tracing.StopAsync(new TracingStopOptions { Path = path });
        _tracingStarted = false;
    }

    public async ValueTask DisposeAsync()
    {
        if (Context is not null)
        {
            if (_tracingStarted)
            {
                await Context.Tracing.StopAsync();
                _tracingStarted = false;
            }

            await Context.CloseAsync();
        }

        if (_browser is not null)
        {
            await _browser.CloseAsync();
        }

        _playwright?.Dispose();
    }

    private static IBrowserType GetBrowserType(IPlaywright playwright, string browser) =>
        browser.ToLowerInvariant() switch
        {
            "chromium" => playwright.Chromium,
            "firefox" => playwright.Firefox,
            "webkit" => playwright.Webkit,
            _ => throw new ArgumentException($"Unsupported browser '{browser}'.", nameof(browser))
        };
}
