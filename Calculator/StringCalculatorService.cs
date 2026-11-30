
namespace Calculator;

public class StringCalculatorService
{
    private readonly StringCalculator _calculator;
    private readonly ICalculationHistory _history;
    private readonly ICalculationLogger _logger;

    public StringCalculatorService(
        StringCalculator calculator,
        ICalculationHistory history,
        ICalculationLogger logger)
    {
        _calculator = calculator;
        _history = history;
        _logger = logger;
    }

    public int Calculate(string input)
    {
        try
        {
            int result = _calculator.Add(input);

            _history.Save(input, result);
            _logger.Log($"Успешно: {input} = {result}");

            return result;
        }
        catch (Exception ex)
        {
            _logger.Log($"Ошибка: {ex.Message}");
            throw;
        }
    }


public int GetSavedCount()
{
    return _history.GetSavedCount();
}

}
