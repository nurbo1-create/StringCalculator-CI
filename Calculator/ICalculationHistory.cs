
namespace Calculator;

public interface ICalculationHistory
{
    void Save(string input, int result);

    int GetSavedCount();
}
