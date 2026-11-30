using System.Net.Http.Json;
using CurrencyExchange.client.Models;
namespace CurrencyExchange.client.Services;

public class ExchangeService
{
    private readonly HttpClient _http;
    public ExchangeService(HttpClient http) => _http = http;

    public async Task<ExchangeResult?> GetExchangeRate(string from, string to)
    {
        return await _http.GetFromJsonAsync<ExchangeResult?>(
            $"latest?from={from}&to={to}"
        );
    }
}