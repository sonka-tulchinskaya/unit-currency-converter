public static class LengthConverter
{
    public static double ConvertLength(double value, string fromUnit, string toUnit)
    {
        double meters = 0;
        if (fromUnit == "m") meters = value;
        else if (fromUnit == "km") meters = value * 1000;
        else if (fromUnit == "mi") meters = value * 1609.344;

        if (toUnit == "km") return meters / 1000;
        if (toUnit == "mi") return meters / 1609.344;
        return meters;
    }
}