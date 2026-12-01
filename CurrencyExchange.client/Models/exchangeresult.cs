namespace CurrencyExchange.client.Models;

public class ExchangeResult
{
    public double Amount {get; set; }
    public string Base { get; set; } = "";
    public DateTime Date { get; set; }
    public Dictionary<string, decimal> Rates { get; set; } = new();
}