// Конвертер температуры: Цельсий (c), Фаренгейт (f), Кельвин (k)
public static class TemperatureConverter
{
    // На сколько Кельвин отличается от Цельсия
    const double KelvinShift = 273.15;
    // Переводит температуру из одной единицы в другую
    public static double ConvertTemperature(double value, string fromUnit, string toUnit)
    {
        // Проверяем названия единиц
        if (fromUnit != "c" && fromUnit != "f" && fromUnit != "k")
            throw new Exception("Неизвестная единица: " + fromUnit);
        if (toUnit != "c" && toUnit != "f" && toUnit != "k")
            throw new Exception("Неизвестная единица: " + toUnit);
        // Сначала переводим всё в градусы Цельсия
        double celsius = value;
        if (fromUnit == "f") celsius = (value - 32) * 5 / 9;
        else if (fromUnit == "k") celsius = value - KelvinShift;
        // Холоднее абсолютного нуля быть не может
        if (celsius < -KelvinShift - 0.000001)
            throw new Exception("Температура ниже абсолютного нуля.");
        // Потом из Цельсия в нужную единицу
        if (toUnit == "f") return celsius * 9 / 5 + 32;
        if (toUnit == "k") return celsius + KelvinShift;
        return celsius;
    }
}