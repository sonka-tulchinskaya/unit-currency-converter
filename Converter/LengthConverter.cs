public static class LengthConverter
{
    const double KmInMeters = 1000;
    const double MileInMeters = 1609.344;

    public static double ConvertLength(double value, string fromUnit, string toUnit)
    {
        double meters = 0;
        if (fromUnit == "m") meters = value;
        else if (fromUnit == "km") meters = value * KmInMeters;
        else if (fromUnit == "mi") meters = value * MileInMeters;

        if (toUnit == "km") return meters / KmInMeters;
        if (toUnit == "mi") return meters / MileInMeters;
        return meters;
    }
}