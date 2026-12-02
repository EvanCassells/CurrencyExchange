using System.Net.Http.Json;
using CurrencyExchange.client.Models;
namespace CurrencyExchange.client.Services;

public class ExchangeService
{
    private readonly HttpClient _http;
    public ExchangeService(HttpClient http) => _http = http;

    public async Task<ExchangeResult?> GetExchangeRate(decimal amount, string from, string to)
    {
        try
        {
            return await _http.GetFromJsonAsync<ExchangeResult?>(
                $"latest?amount={amount}&from={from}&to={to}"
            );
        }
        catch (HttpRequestException e)
        {
            Console.WriteLine(e);
            return null;
        }
    }

    public async Task<Dictionary<string, string>?> GetCurrencies()
    {
        try
        {
            return await _http.GetFromJsonAsync<Dictionary<string, string>>(
                "currencies"
            );
        }
        catch (HttpRequestException e)
        {
            Console.WriteLine(e);
            return null;
        }
    }
}