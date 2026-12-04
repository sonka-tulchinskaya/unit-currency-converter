if (value < 0)
    throw new Exception("Вес не может быть отрицательным.");
if (fromUnit != "kg" && fromUnit != "g" && fromUnit != "lb")
    throw new Exception("Неизвестная единица: " + fromUnit);
if (toUnit != "kg" && toUnit != "g" && toUnit != "lb")
    throw new Exception("Неизвестная единица: " + toUnit);