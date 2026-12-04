if (amount < 0)
    throw new Exception("Сумма не может быть отрицательной.");
if (fromCurrency != "USD" && fromCurrency != "EUR" && fromCurrency != "RUB" && fromCurrency != "GBP")
    throw new Exception("Неизвестная валюта: " + fromCurrency);
if (toCurrency != "USD" && toCurrency != "EUR" && toCurrency != "RUB" && toCurrency != "GBP")
    throw new Exception("Неизвестная валюта: " + toCurrency);