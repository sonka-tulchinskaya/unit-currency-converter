public static class TemperatureConverter
{
    public static double ConvertTemperature(double value, string fromUnit, string toUnit)
    {
        double celsius = value;
        if (fromUnit == "f") celsius = (value - 32) * 5 / 9;
        else if (fromUnit == "k") celsius = value - 273.15;
        if (toUnit == "f") return celsius * 9 / 5 + 32;
        if (toUnit == "k") return celsius + 273.15;
        return celsius;
    }
}