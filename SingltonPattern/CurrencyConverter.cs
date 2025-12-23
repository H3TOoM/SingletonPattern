using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace SingltonPattern
{
    public class CurrencyConverter
    {
        private IEnumerable<ExchangeRate> _exchangeRates;
        private CurrencyConverter()
        {
            LoadExchangeRates();
        }

        // Singleton instance
        private static CurrencyConverter _instance;
        // lock object for thread safety
        private static readonly object _lock = new object();
        public static CurrencyConverter Instance
        {
            get
            {
                lock (_lock)
                {
                    if (_instance == null)
                        _instance = new CurrencyConverter();
                }
                return _instance;
            }
        }

        private void LoadExchangeRates()
        {
            Thread.Sleep(2000); // Simulate a delay for loading exchange rates
            _exchangeRates = new List<ExchangeRate>
            {
                new ExchangeRate("USD", "EUR", 0.85m),
                new ExchangeRate("EUR", "USD", 1.18m),
                new ExchangeRate("GBP", "USD", 1.39m)
            };
        }


        // Method to convert currency
        // fromCurrency: The currency code to convert from
        // toCurrency: The currency code to convert to
        // amount: The amount to convert
        // Returns: The converted amount
        public decimal Convert(string fromCurrency, string toCurrency, decimal amount)
        {
            var rate = GetExchangeRate(fromCurrency, toCurrency);
            if (rate == null)
            {
                throw new InvalidOperationException("Exchange rate not found.");
            }
            return amount * rate.Rate;
        }

        // Helper method to get the exchange rate
        private ExchangeRate GetExchangeRate(string fromCurrency, string toCurrency)
        {
            var rate = _exchangeRates.FirstOrDefault(r => r.BasicCurrency == fromCurrency && r.TargetCurrency == toCurrency);
            return rate;    
        }
    }
}
