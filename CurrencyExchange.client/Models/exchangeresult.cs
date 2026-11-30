namespace CurrencyExchange.client.Models;

public class ExchangeResult
{
    public string Base { get; set; } = "";
    public DateTime Date { get; set; }
    public Dictionary<string, decimal> Rates { get; set; } = new();
}