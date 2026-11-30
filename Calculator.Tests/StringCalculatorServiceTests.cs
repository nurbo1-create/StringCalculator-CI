
using NUnit.Framework;
using Moq;

namespace Calculator.Tests;

[TestFixture]
[Category("Regression")]
public class StringCalculatorServiceTests
{
    [Test]
    [Category("Smoke")]
    public void Calculate_ValidInput_SavesAndLogs()
    {
        // Создаём Mock-объекты
        var historyMock = new Mock<ICalculationHistory>();
        var loggerMock = new Mock<ICalculationLogger>();

        // Настраиваем заглушку
        historyMock
            .Setup(h => h.Save("1,2,3", 6));

        // Создаём сервис с подставными зависимостями
        var service = new StringCalculatorService(
            new StringCalculator(),
            historyMock.Object,
            loggerMock.Object);

        // Выполняем вычисление
        int result = service.Calculate("1,2,3");

        // Проверяем результат
        Assert.That(result, Is.EqualTo(6));

        // Проверяем взаимодействия
        historyMock.Verify(
            h => h.Save("1,2,3", 6),
            Times.Once);

        loggerMock.Verify(
            l => l.Log("Успешно: 1,2,3 = 6"),
            Times.Once);
    }



[Test]
public void Calculate_HistoryError_LogsAndThrows()
{
    var historyMock = new Mock<ICalculationHistory>();
    var loggerMock = new Mock<ICalculationLogger>();

    // Имитируем ошибку сохранения истории
    historyMock
        .Setup(h => h.Save("1,2,3", 6))
        .Throws(new InvalidOperationException(
            "Ошибка сохранения"));

    var service = new StringCalculatorService(
        new StringCalculator(),
        historyMock.Object,
        loggerMock.Object);

    // Проверяем, что ошибка передаётся вызывающему коду
    Assert.Throws<InvalidOperationException>(
        () => service.Calculate("1,2,3"));

    // Проверяем попытку сохранения
    historyMock.Verify(
        h => h.Save("1,2,3", 6),
        Times.Once());

    // Проверяем запись ошибки в журнал
    loggerMock.Verify(
        l => l.Log("Ошибка: Ошибка сохранения"),
        Times.Once());
}


[Test]
public void Calculate_WithFakeHistory_SavesResult()
{
    var fakeHistory = new FakeCalculationHistory();
    var loggerMock = new Mock<ICalculationLogger>();

    var service = new StringCalculatorService(
        new StringCalculator(),
        fakeHistory,
        loggerMock.Object);

    int result = service.Calculate("10,20,30");

    // Проверяем вычисление
    Assert.That(result, Is.EqualTo(60));

    // Проверяем количество сохранённых записей
    Assert.That(fakeHistory.Records.Count, Is.EqualTo(1));

    // Проверяем сохранённые данные
    Assert.That(fakeHistory.Records[0].Input,
        Is.EqualTo("10,20,30"));

    Assert.That(fakeHistory.Records[0].Result,
        Is.EqualTo(60));
}

[Test]
public void GetSavedCount_WithStub_ReturnsExpectedCount()
{
    var historyMock = new Mock<ICalculationHistory>();
    var loggerMock = new Mock<ICalculationLogger>();

    // Заглушка возвращает заранее заданное значение
    historyMock
        .Setup(h => h.GetSavedCount())
        .Returns(5);

    var service = new StringCalculatorService(
        new StringCalculator(),
        historyMock.Object,
        loggerMock.Object);

    int count = service.GetSavedCount();

    Assert.That(count, Is.EqualTo(5));

    historyMock.Verify(
        h => h.GetSavedCount(),
        Times.Once());
}

}
