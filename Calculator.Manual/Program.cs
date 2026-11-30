
using Calculator;

var calc = new StringCalculator();

Console.WriteLine("=== StringCalculator ===");
Console.WriteLine("Ручное тестирование калькулятора");
Console.WriteLine("Введите числа через запятую.");
Console.WriteLine("Для переноса строки используйте \\n.");
Console.WriteLine("Для выхода введите exit.");

while (true)
{
    Console.Write("\nВведите строку: ");

    string? input = Console.ReadLine();

    // Завершение программы
    if (input == null)
    {
        break;
    }

    // Удаляем случайные пробелы в начале и конце
    input = input.Trim();

    if (input.Equals("exit",
        StringComparison.OrdinalIgnoreCase))
    {
        Console.WriteLine("Программа завершена.");
        break;
    }

    try
    {
        // Преобразуем \n в настоящий перенос строки
        input = input.Replace("\\n", "\n");

        // Передаем данные в StringCalculator
        int result = calc.Add(input);

        Console.WriteLine($"Результат: {result}");
    }
    catch (FormatException ex)
    {
        Console.WriteLine($"Ошибка формата: {ex.Message}");
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"Ошибка аргумента: {ex.Message}");
    }
    catch (OverflowException ex)
    {
        Console.WriteLine($"Ошибка переполнения: {ex.Message}");
    }
}
