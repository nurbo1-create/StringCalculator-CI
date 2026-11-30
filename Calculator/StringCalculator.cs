namespace Calculator;

/// <summary>
/// Жолдық калькулятор (TDD классикалық жаттығуы — "String Calculator Kata").
/// Жолда бөлгіштер арқылы жазылған сандарды қосады.
/// </summary>
public class StringCalculator
{
    private const int MaxValue = 1000;
    private static readonly string[] DefaultDelimiters = { ",", "\n" };

    public int Add(string? numbers)
    {
        if (string.IsNullOrEmpty(numbers))
            return 0;

        var (delimiters, body) = ExtractDelimiters(numbers);

        var values = body
            .Split(delimiters, StringSplitOptions.None)
            .Select(ParseNumber)
            .ToList();

        var negatives = values.Where(v => v < 0).ToList();
        if (negatives.Count > 0)
            throw new ArgumentException(
                "Теріс сандарға рұқсат етілмейді: " + string.Join(", ", negatives));

        return values.Where(v => v <= MaxValue).Sum();
    }

    // Тақырып пішімі: "//;\n", "//[***]\n" немесе "//[*][%]\n"
    private static (string[] Delimiters, string Body) ExtractDelimiters(string input)
    {
        if (!input.StartsWith("//"))
            return (DefaultDelimiters, input);

        int newLine = input.IndexOf('\n');
        if (newLine < 0)
            throw new FormatException("Бөлгіш сипаттамасынан кейін жол ауыстыру күтіледі.");

        string header = input.Substring(2, newLine - 2);
        
        if (header.StartsWith('[') && !header.EndsWith(']'))
        {
            throw new FormatException(
                "Ошибка: отсутствует закрывающая скобка разделителя.");
        }


        IEnumerable<string> custom = header.StartsWith('[') && header.EndsWith(']')
            ? header.Substring(1, header.Length - 2).Split("][")
            : new[] { header };

        return (DefaultDelimiters.Concat(custom).ToArray(), input[(newLine + 1)..]);
    }

    private static int ParseNumber(string token)
    {
        if (!int.TryParse(token, out int value))
            throw new FormatException($"Қате сан: '{token}'.");

        return value;
    }
}
