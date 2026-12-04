// Конвертер длины: метры (m), километры (km), мили (mi)
public static class LengthConverter
{
    // Сколько метров в одной единице
    const double KmInMeters = 1000;
    const double MileInMeters = 1609.344;

    // Переводит длину из одной единицы в другую
    public static double ConvertLength(double value, string fromUnit, string toUnit)
    {
        // Проверяем, что данные правильные
        if (value < 0)
            throw new Exception("Длина не может быть отрицательной.");
        if (fromUnit != "m" && fromUnit != "km" && fromUnit != "mi")
            throw new Exception("Неизвестная единица: " + fromUnit);
        if (toUnit != "m" && toUnit != "km" && toUnit != "mi")
            throw new Exception("Неизвестная единица: " + toUnit);

        // Сначала переводим всё в метры
        double meters = 0;
        if (fromUnit == "m") meters = value;
        else if (fromUnit == "km") meters = value * KmInMeters;
        else if (fromUnit == "mi") meters = value * MileInMeters;

        // Потом из метров в нужную единицу
        if (toUnit == "km") return meters / KmInMeters;
        if (toUnit == "mi") return meters / MileInMeters;
        return meters;
    }
}