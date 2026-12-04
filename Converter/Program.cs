Console.OutputEncoding = System.Text.Encoding.UTF8;

while (true)
{
    Console.WriteLine();
    Console.WriteLine("* Конвертер величин и валют *");
    Console.WriteLine("1. Длина");
    Console.WriteLine("2. Температура");
    Console.WriteLine("3. Вес");
    Console.WriteLine("4. Валюта");
    Console.WriteLine("0. Выход");
    Console.Write("Выберите пункт: ");
    string choice = Console.ReadLine();

    if (choice == "0") break;

    // ПУНКТЫ МЕНЮ
    if (choice == "1")
    {
        try
        {
            Console.Write("Число: ");
            double value = double.Parse(Console.ReadLine());
            Console.Write("Из (m, km, mi): ");
            string fromUnit = Console.ReadLine();
            Console.Write("В (m, km, mi): ");
            string toUnit = Console.ReadLine();
            Console.WriteLine("Результат: " + LengthConverter.ConvertLength(value, fromUnit, toUnit));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ошибка: " + ex.Message);
        }
        continue;
    }

    if (choice == "3")
    {
        try
        {
            Console.Write("Вес: ");
            double value = double.Parse(Console.ReadLine());
            Console.Write("Из (kg, g, lb): ");
            string fromUnit = Console.ReadLine();
            Console.Write("В (kg, g, lb): ");
            string toUnit = Console.ReadLine();
            Console.WriteLine("Результат: " + WeightConverter.ConvertWeight(value, fromUnit, toUnit));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ошибка: " + ex.Message);
        }
        continue;
    }

    if (choice == "2")
    {
        try
        {
            Console.Write("Температура: ");
            double value = double.Parse(Console.ReadLine());
            Console.Write("Из (c, f, k): ");
            string fromUnit = Console.ReadLine();
            Console.Write("В (c, f, k): ");
            string toUnit = Console.ReadLine();
            Console.WriteLine("Результат: " + TemperatureConverter.ConvertTemperature(value, fromUnit, toUnit));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ошибка: " + ex.Message);
        }
        continue;
    }

    if (choice == "4")
    {
        try
        {
            Console.Write("Сумма: ");
            double value = double.Parse(Console.ReadLine());
            Console.Write("Из (USD, EUR, RUB, GBP): ");
            string fromUnit = Console.ReadLine();
            Console.Write("В (USD, EUR, RUB, GBP): ");
            string toUnit = Console.ReadLine();
            Console.WriteLine("Результат: " + CurrencyConverter.ConvertCurrency(value, fromUnit, toUnit));
        }
        catch (Exception ex)
        {
            Console.WriteLine("Ошибка: " + ex.Message);
        }
        continue;
    }

    Console.WriteLine("Этот пункт пока не готов.");
}
