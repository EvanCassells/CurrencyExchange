using Microsoft.Playwright;
using Microsoft.Playwright.Xunit;
using Xunit;

namespace CurrencyExchange.tests.E2ETests;

public class E2ETests : PageTest
{
    private const string AppUrl = "http://localhost:5161";

    private async Task OpenApp()
    {
        await Page.GotoAsync(AppUrl);
        await Page.Locator("select").First.WaitForAsync(new() { Timeout = 30000 });
    }

    [Fact]
    public async Task Page_Loads()
    {
        await OpenApp();
        await Expect(Page.Locator("h1")).ToHaveTextAsync("Exchange Currency here");
    }
}