using GTLeap.Base;
using GTLeap.Utils;
using Reqnroll;
using Reqnroll.BoDi;

namespace GTLeap.Hooks;

[Binding]
public sealed class BrowserHooks
{
    private readonly IObjectContainer _container;

    public BrowserHooks(IObjectContainer container)
    {
        _container = container;
    }

    [BeforeScenario(Order = 0)]
    public async Task StartBrowserAsync()
    {
        var config = new ConfigReader();
        var session = new BrowserSession(config);

        await session.StartAsync();
        _container.RegisterInstanceAs(config);
        _container.RegisterInstanceAs(session);
        _container.RegisterInstanceAs(session.Page);
    }

    [AfterScenario(Order = 1000)]
    public async Task StopBrowserAsync()
    {
        if (_container.IsRegistered<BrowserSession>())
        {
            await _container.Resolve<BrowserSession>().DisposeAsync();
        }
    }
}
