public static class LengthConverter
{
    const double KmInMeters = 1000;
    const double MileInMeters = 1609.344;

    public static double ConvertLength(double value, string fromUnit, string toUnit)
    {
        if (value < 0)
            throw new Exception("Длина не может быть отрицательной.");
        if (fromUnit != "m" && fromUnit != "km" && fromUnit != "mi")
            throw new Exception("Неизвестная единица: " + fromUnit);
        if (toUnit != "m" && toUnit != "km" && toUnit != "mi")
            throw new Exception("Неизвестная единица: " + toUnit);
        double meters = 0;
        if (fromUnit == "m") meters = value;
        else if (fromUnit == "km") meters = value * KmInMeters;
        else if (fromUnit == "mi") meters = value * MileInMeters;

        if (toUnit == "km") return meters / KmInMeters;
        if (toUnit == "mi") return meters / MileInMeters;
        return meters;
    }
}