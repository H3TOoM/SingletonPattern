using SingltonPattern;
while (true)
{
    Console.WriteLine("Starting currency conversion...");
    Console.Write("Enter source currency (e.g., USD): ");
    var baseCurrency = Console.ReadLine();
    Console.Write("Enter target currency (e.g., EUR): ");
    var targetCurrency = Console.ReadLine();
    Console.Write("Enter amount to convert: ");
    var amount = decimal.Parse(Console.ReadLine());

    var result = CurrencyConverter.Instance.Convert(baseCurrency, targetCurrency, amount);
    Console.WriteLine($"Converted amount: {result}");
    Console.WriteLine("-----------------------------------");
}