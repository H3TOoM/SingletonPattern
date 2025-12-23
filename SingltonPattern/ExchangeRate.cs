using System;
using System.Collections.Generic;
using System.Text;

namespace SingltonPattern
{
    public class ExchangeRate
    {
        public ExchangeRate(string basicCurrency, string targetCurrency, decimal rate)
        {
            BasicCurrency = basicCurrency;
            TargetCurrency = targetCurrency;
            Rate = rate;
        }

        public string BasicCurrency { get;  }
        public string TargetCurrency { get; }
        public decimal Rate { get; }
    }
}
