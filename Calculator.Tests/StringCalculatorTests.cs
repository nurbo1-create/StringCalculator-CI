using NUnit.Framework;

namespace Calculator.Tests;

// Весь класс входит в полный регрессионный набор (Regression).
// Отдельные базовые проверки дополнительно помечены как дымовые (Smoke).
[TestFixture]
[Category("Regression")]
public class StringCalculatorTests
{
    private StringCalculator _calc = null!;

    [SetUp]
    public void SetUp() => _calc = new StringCalculator();

    // 1-цикл: бос жол
    [TestCase("")]
    [TestCase(null)]
    [Category("Smoke")]
    public void Add_EmptyOrNull_ReturnsZero(string? input)
    {
        Assert.That(_calc.Add(input), Is.EqualTo(0));
    }

    // 2-цикл: бір сан
    [TestCase("1", 1)]
    [TestCase("42", 42)]
    [Category("Smoke")]
    public void Add_SingleNumber_ReturnsThatNumber(string input, int expected)
    {
        Assert.That(_calc.Add(input), Is.EqualTo(expected));
    }

    // 3–4-цикл: екі сан және кез келген мөлшердегі сандар
    [TestCase("1,2", 3)]
    [TestCase("1,2,3,4,5", 15)]
    [Category("Smoke")]
    public void Add_SeveralNumbers_ReturnsSum(string input, int expected)
    {
        Assert.That(_calc.Add(input), Is.EqualTo(expected));
    }

    // 5-цикл: жол ауыстыру бөлгіш ретінде
    [Test]
    public void Add_NewLineAsDelimiter_ReturnsSum()
    {
        Assert.That(_calc.Add("1\n2,3"), Is.EqualTo(6));
    }

    // 6-цикл: пайдаланушы бөлгіші
    [Test]
    [Category("Smoke")]
    public void Add_CustomDelimiter_ReturnsSum()
    {
        Assert.That(_calc.Add("//;\n1;2"), Is.EqualTo(3));
    }

    // 7-цикл: теріс сандар
    [Test]
    [Category("Smoke")]
    public void Add_NegativeNumbers_ThrowsWithAllNegativesInMessage()
    {
        var ex = Assert.Throws<ArgumentException>(() => _calc.Add("1,-2,-3"));
        Assert.That(ex!.Message, Does.Contain("-2, -3"));
    }

    // 8-цикл: 1000-нан үлкен сандар ескерілмейді
    [TestCase("2,1001", 2)]
    [TestCase("1000,1", 1001)]
    public void Add_NumbersGreaterThan1000_AreIgnored(string input, int expected)
    {
        Assert.That(_calc.Add(input), Is.EqualTo(expected));
    }

    // 9-цикл: кез келген ұзындықтағы бөлгіш
    [Test]
    public void Add_LongDelimiter_ReturnsSum()
    {
        Assert.That(_calc.Add("//[***]\n1***2***3"), Is.EqualTo(6));
    }

    // 10-цикл: бірнеше бөлгіш
    [Test]
    public void Add_MultipleDelimiters_ReturnsSum()
    {
        Assert.That(_calc.Add("//[*][%%]\n1*2%%3"), Is.EqualTo(6));
    }

    // 11-цикл: қате енгізу
    [TestCase("1,a")]
    [TestCase("1,\n")]
    [TestCase("//;1;2")]
    public void Add_InvalidInput_ThrowsFormatException(string input)
    {
        Assert.Throws<FormatException>(() => _calc.Add(input));
    }
    


// Лабораторная №4. Системное тестирование
// 1. Функциональное тестирование
[Test]
public void SystemTest_FunctionalTest()
{
    Assert.That(_calc.Add("1,2,3,4,5"), Is.EqualTo(15));
    Assert.That(_calc.Add("1\n2,3"), Is.EqualTo(6));
    Assert.That(_calc.Add("//;\n10;20;30"), Is.EqualTo(60));
    Assert.That(_calc.Add("//[***]\n5***10***15"), Is.EqualTo(30));
}

// 2. Тестирование производительности
[Test]
public void SystemTest_Performance()
{
    var numbers = string.Join(",", Enumerable.Range(1, 1000));

    var stopwatch = System.Diagnostics.Stopwatch.StartNew();

    var result = _calc.Add(numbers);

    stopwatch.Stop();

    Assert.That(result, Is.EqualTo(500500));
    Assert.That(stopwatch.ElapsedMilliseconds, Is.LessThan(1000));
}

// 3. Нагрузочное тестирование
[Test]
public void SystemTest_LoadTest()
{
    const int iterations = 10000;

    for (int i = 0; i < iterations; i++)
    {
        var result = _calc.Add("1,2,3,4,5");
        Assert.That(result, Is.EqualTo(15));
    }
}

// 4. Тестирование надежности и восстановления после ошибок
[Test]
public void SystemTest_ReliabilityAfterInvalidInput()
{
    // Сначала передаем неправильные данные
    Assert.Throws<FormatException>(() => _calc.Add("1,abc,3"));

    // После ошибки система должна продолжать нормально работать
    var result = _calc.Add("10,20,30");

    Assert.That(result, Is.EqualTo(60));
}



    // Лабораторная: тестирование методом черного ящика
    // Анализ граничных значений

    [TestCase("999,1", 1000)]
    [TestCase("1000,1", 1001)]
    [TestCase("1001,1", 1)]
    public void BlackBox_BoundaryValues_ReturnsExpected(
        string input, int expected)
    {
        Assert.That(_calc.Add(input), Is.EqualTo(expected));
    }




    // Классы эквивалентности: допустимые данные
    [TestCase("", 0)]
    [TestCase("5", 5)]
    [TestCase("1,2,3", 6)]
    [TestCase("2,1001", 2)]
    [TestCase("//;\n1;2", 3)]
    public void BlackBox_ValidClasses(string input, int expected)
    {
        Assert.That(_calc.Add(input), Is.EqualTo(expected));
    }

    // Классы эквивалентности: недопустимые данные
    [TestCase("1,abc")]
    [TestCase("1,")]
    [TestCase("//;1;2")]
    public void BlackBox_InvalidFormatClasses(string input)
    {
        Assert.Throws<FormatException>(() => _calc.Add(input));
    }

    // Отрицательные числа
    [TestCase("-1")]
    [TestCase("1,-2")]
    public void BlackBox_NegativeClasses(string input)
    {
        Assert.Throws<ArgumentException>(() => _calc.Add(input));
    }

// Белый ящик: проверка непокрытого условия

[Test]
public void WhiteBox_UnclosedDelimiter_ThrowsFormatException()
{
    Assert.Throws<FormatException>(
        () => _calc.Add("//[***\n1[***2"));
}


    // Практическое задание 14. Регрессионный тест.
    // Регрессия: после рефакторинга условие "v <= MaxValue" было заменено на "v < MaxValue",
    // и число 1000 (граница допустимого диапазона) перестало учитываться в сумме.
    // Тест закрепляет правильное поведение, чтобы ошибка не вернулась.
    [TestCase("1000", 1000)]
    [TestCase("1000,1000", 2000)]
    [TestCase("//;\n1000;1", 1001)]
    [Category("Regression")]
    public void Regression_Number1000_IsIncludedInSum(string input, int expected)
    {
        Assert.That(_calc.Add(input), Is.EqualTo(expected));
    }

}


