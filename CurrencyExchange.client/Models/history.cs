namespace CurrencyExchange.client.Models;

public class HistoryItem
{
    public decimal Amount { get; set; }
    public string From { get; set; } = "";
    public string To { get; set; } = "";
    public decimal Result { get; set; }
}