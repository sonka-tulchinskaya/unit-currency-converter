public static class WeightConverter
{
    const double GramsInKg = 1000;
    const double PoundInKg = 0.45359237;

    public static double ConvertWeight(double value, string fromUnit, string toUnit)
    {
        double kg = 0;
        if (fromUnit == "kg") kg = value;
        else if (fromUnit == "g") kg = value / GramsInKg;
        else if (fromUnit == "lb") kg = value * PoundInKg;

        if (toUnit == "g") return kg * GramsInKg;
        if (toUnit == "lb") return kg / PoundInKg;
        return kg;
    }
}