public static class CurrencyConverter
{
    const double EurPerUsd = 0.92;
    const double RubPerUsd = 90;
    const double GbpPerUsd = 0.79;

    public static double ConvertCurrency(double amount, string fromCurrency, string toCurrency)
    {
        double usd = 0;
        if (fromCurrency == "USD") usd = amount;
        else if (fromCurrency == "EUR") usd = amount / EurPerUsd;
        else if (fromCurrency == "RUB") usd = amount / RubPerUsd;
        else if (fromCurrency == "GBP") usd = amount / GbpPerUsd;

        if (toCurrency == "EUR") return usd * EurPerUsd;
        if (toCurrency == "RUB") return usd * RubPerUsd;
        if (toCurrency == "GBP") return usd * GbpPerUsd;
        return usd;
    }
}