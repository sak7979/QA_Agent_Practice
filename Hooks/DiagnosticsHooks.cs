using GTLeap.Base;
using Reqnroll;
using Reqnroll.BoDi;

namespace GTLeap.Hooks;

[Binding]
public sealed class DiagnosticsHooks
{
    private readonly IObjectContainer _container;
    private readonly ScenarioContext _scenarioContext;

    public DiagnosticsHooks(IObjectContainer container, ScenarioContext scenarioContext)
    {
        _container = container;
        _scenarioContext = scenarioContext;
    }

    [AfterScenario(Order = 900)]
    public async Task CaptureFailureAsync()
    {
        if (_scenarioContext.TestError is null || !_container.IsRegistered<BrowserSession>())
        {
            return;
        }

        var session = _container.Resolve<BrowserSession>();
        var scenarioName = $"{Sanitize(_scenarioContext.ScenarioInfo.Title)}_{Guid.NewGuid():N}";
        Directory.CreateDirectory("Screenshots");
        Directory.CreateDirectory("Traces");

        await session.Page.ScreenshotAsync(new()
        {
            Path = Path.Combine("Screenshots", $"{scenarioName}.png"),
            FullPage = true
        });

        await session.SaveTraceAsync(Path.Combine("Traces", $"{scenarioName}.zip"));
    }

    private static string Sanitize(string value) =>
        string.Join("_", value.Split(Path.GetInvalidFileNameChars(), StringSplitOptions.RemoveEmptyEntries));
}