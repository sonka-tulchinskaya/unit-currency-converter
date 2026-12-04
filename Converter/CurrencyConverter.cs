public static class CurrencyConverter
{
    public static double ConvertCurrency(double amount, string fromCurrency, string toCurrency)
    {
        double usd = 0;
        if (fromCurrency == "USD") usd = amount;
        else if (fromCurrency == "EUR") usd = amount / 0.92;
        else if (fromCurrency == "RUB") usd = amount / 90;
        else if (fromCurrency == "GBP") usd = amount / 0.79;

        if (toCurrency == "EUR") return usd * 0.92;
        if (toCurrency == "RUB") return usd * 90;
        if (toCurrency == "GBP") return usd * 0.79;
        return usd;
    }
}