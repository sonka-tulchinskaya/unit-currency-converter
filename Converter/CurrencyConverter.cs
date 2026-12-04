// Конвертер валют: USD, EUR, RUB, GBP
public static class CurrencyConverter
{
    // Учебные курсы: сколько единиц валюты стоит 1 доллар
    const double EurPerUsd = 0.92;
    const double RubPerUsd = 90;
    const double GbpPerUsd = 0.79;

    // Переводит сумму из одной валюты в другую
    public static double ConvertCurrency(double amount, string fromCurrency, string toCurrency)
    {
        // Проверяем, что данные правильные
        if (amount < 0)
            throw new Exception("Сумма не может быть отрицательной.");
        if (fromCurrency != "USD" && fromCurrency != "EUR" && fromCurrency != "RUB" && fromCurrency != "GBP")
            throw new Exception("Неизвестная валюта: " + fromCurrency);
        if (toCurrency != "USD" && toCurrency != "EUR" && toCurrency != "RUB" && toCurrency != "GBP")
            throw new Exception("Неизвестная валюта: " + toCurrency);

        // Сначала переводим всё в доллары
        double usd = 0;
        if (fromCurrency == "USD") usd = amount;
        else if (fromCurrency == "EUR") usd = amount / EurPerUsd;
        else if (fromCurrency == "RUB") usd = amount / RubPerUsd;
        else if (fromCurrency == "GBP") usd = amount / GbpPerUsd;

        // Потом из долларов в нужную валюту
        if (toCurrency == "EUR") return usd * EurPerUsd;
        if (toCurrency == "RUB") return usd * RubPerUsd;
        if (toCurrency == "GBP") return usd * GbpPerUsd;
        return usd;
    }
}