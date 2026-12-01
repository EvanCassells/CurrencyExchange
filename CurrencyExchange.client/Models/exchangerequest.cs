using System.ComponentModel.DataAnnotations;
namespace CurrencyExchange.client.Models;
public class ExchangeRequest
{
    [Required, Range(0.01, 1_000_000)] public decimal Amount { get; set; } = 1;
    [Required] public string From { get; set; } = "EUR";
    [Required] public string To { get; set; } = "USD";
}