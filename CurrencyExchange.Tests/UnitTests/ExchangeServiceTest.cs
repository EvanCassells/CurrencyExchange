using CurrencyExchange.client.Services;
using System.ComponentModel.DataAnnotations;
using CurrencyExchange.client.Models;
using Xunit;

namespace CurrencyExchange.UnitTests;

public class ExchangeServiceTest
{
    private ExchangeService UseAPI()
    {
        var http = new HttpClient { BaseAddress = new Uri("https://api.frankfurter.dev/v1/") };
        return new ExchangeService(http);
    }

    private bool IsValid(ExchangeRequest request)
    {
        var context = new ValidationContext(request);
        return Validator.TryValidateObject(request, context, null, true);
    }

    [Fact]
    public void Amount_Of_10_Is_Valid()
    {
        var request = new ExchangeRequest { Amount = 10 };
        Assert.True(IsValid(request));
    }

    [Fact]
    public void Amount_Of_0_Not_Valid()
    {
        var request = new ExchangeRequest { Amount = 0 };
        Assert.False(IsValid(request));
    }

    [Fact]
    public void Negative_Amount_Not_Valid()
    {
        var request = new ExchangeRequest { Amount = -5 };
        Assert.False(IsValid(request));
    }

    [Fact]
    public async Task GetCurrencies_Returns_Currency()
    {
        var currencies = await UseAPI().GetCurrencies();
        Assert.True(currencies!.ContainsKey("EUR"));
    }

    [Fact]
    public async Task GetExchangeRate_Returns_Rate()
    {
        var result = await UseAPI().GetExchangeRate(10, "EUR", "USD");
        Assert.True(result?.Rates["USD"] > 0);
    }
}