public static class TemperatureConverter
{
    const double KelvinShift = 273.15;
    public static double ConvertTemperature(double value, string fromUnit, string toUnit)
    {
        double celsius = value;
        if (fromUnit == "f") celsius = (value - 32) * 5 / 9;
        else if (fromUnit == "k") celsius = value - KelvinShift;
        if (toUnit == "f") return celsius * 9 / 5 + 32;
        if (toUnit == "k") return celsius + KelvinShift;
        return celsius;
    }
}