// Конвертер веса: килограммы (kg), граммы (g), фунты (lb)
public static class WeightConverter
{
    // Сколько граммов в килограмме и сколько килограммов в фунте
    const double GramsInKg = 1000;
    const double PoundInKg = 0.45359237;

    // Переводит вес из одной единицы в другую
    public static double ConvertWeight(double value, string fromUnit, string toUnit)
    {
        // Проверяем, что данные правильные
        if (value < 0)
            throw new Exception("Вес не может быть отрицательным.");
        if (fromUnit != "kg" && fromUnit != "g" && fromUnit != "lb")
            throw new Exception("Неизвестная единица: " + fromUnit);
        if (toUnit != "kg" && toUnit != "g" && toUnit != "lb")
            throw new Exception("Неизвестная единица: " + toUnit);

        // Сначала переводим всё в килограммы
        double kg = 0;
        if (fromUnit == "kg") kg = value;
        else if (fromUnit == "g") kg = value / GramsInKg;
        else if (fromUnit == "lb") kg = value * PoundInKg;

        // Потом из килограммов в нужную единицу
        if (toUnit == "g") return kg * GramsInKg;
        if (toUnit == "lb") return kg / PoundInKg;
        return kg;
    }
}