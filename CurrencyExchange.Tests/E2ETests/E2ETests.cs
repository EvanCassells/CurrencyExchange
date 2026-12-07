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

    [Fact]
    public async Task Convert_Shows_Result()
    {
        await OpenApp();
        await Page.Locator("input").FillAsync("10");
        await Page.GetByText("Convert", new() { Exact = true }).ClickAsync();

        await Expect(Page.Locator(".alert-success")).ToContainTextAsync("10.0 EUR =");
    }

    [Fact]
    public async Task Same_Currency_Shows_Error()
    {
        await OpenApp();
        await Page.Locator("select").Nth(1).SelectOptionAsync("EUR");   // To = EUR, same as From
        await Page.GetByText("Convert", new() { Exact = true }).ClickAsync();

        await Expect(Page.Locator(".alert-danger")).ToHaveTextAsync("Please pick two different currencies!");
    }

    [Fact]
    public async Task Swap_Switches_Currencies()
    {
        await OpenApp();
        await Page.GetByText("Swap").ClickAsync();

        await Expect(Page.Locator("select").Nth(0)).ToHaveValueAsync("USD");
        await Expect(Page.Locator("select").Nth(1)).ToHaveValueAsync("EUR");
    }

    [Fact]
    public async Task History_Adds_Row_And_Clear_Removes_It()
    {
        await OpenApp();
        await Page.GetByText("Convert", new() { Exact = true }).ClickAsync();
        await Expect(Page.Locator("tbody tr")).ToHaveCountAsync(1);

        await Page.GetByText("Clear history").ClickAsync();
        await Expect(Page.Locator("table")).ToHaveCountAsync(0);
    }
}
