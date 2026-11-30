
using System.Collections.Generic;

namespace Calculator.Tests;

public class FakeCalculationHistory : ICalculationHistory
{
    public List<(string Input, int Result)> Records { get; }
        = new();

    public void Save(string input, int result)
    {
        Records.Add((input, result));
    }

    public int GetSavedCount()
    {
        return Records.Count;
    }
}
