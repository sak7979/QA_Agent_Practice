using Microsoft.Playwright;
using NUnit.Framework;
using Reqnroll;
//[assembly: Parallelizable(ParallelScope.Fixtures)]
//[assembly: LevelOfParallelism(2)]

namespace demosite.Base

{
    public abstract class Baseclass
    {
        private static readonly object _logLock = new();
        protected static IPlaywright playwright = null!;
        protected static IBrowser browser = null!;
        protected static IBrowserContext context = null!;
        public static IPage page = null!;

        [BeforeScenario]
        public async Task Setup()
        {
            if (page != null && !page.IsClosed)
            {
                Console.WriteLine("setup already done");
                return;
            }

            playwright = await Microsoft.Playwright.Playwright.CreateAsync();

            browser = await playwright.Chromium.LaunchAsync(
                new BrowserTypeLaunchOptions
                {
                    Headless = false,
                    SlowMo = 800
                });

            context = await browser.NewContextAsync(
                new BrowserNewContextOptions
                {
                    RecordVideoDir = "Videos"
                });

            page = await context.NewPageAsync();

            await context.Tracing.StartAsync(
                new TracingStartOptions
                {
                    Screenshots = true,
                    Snapshots = true,
                    Sources = true
                });

            Directory.CreateDirectory("Logs");

            page.Console += (_, msg) =>
            {
                lock (_logLock)
                {
                    File.AppendAllText(
                        @"Logs\ConsoleLogs.txt",
                        $"{DateTime.Now} | {msg.Type} | {msg.Text}{Environment.NewLine}");
                }

            };
        }

        [AfterScenario]
        public async Task TearDown()
        {
            try
            {
                if (context != null)
                    await context.Tracing.StopAsync();
            }
            catch
            {
            }

            if (context != null)
                await context.CloseAsync();

            if (browser != null)
                await browser.CloseAsync();

            playwright?.Dispose();

            page = null!;
            context = null!;
            browser = null!;
        }
    }
}