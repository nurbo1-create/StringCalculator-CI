# StringCalculator — TDD жаттығуы (ЗЖ №2–3)

Жоба екі бөліктен тұрады:

- `Calculator/` — тестіленетін кластар кітапханасы (`StringCalculator.cs`);
- `Calculator.Tests/` — NUnit 4 модульдік тесттері (`StringCalculatorTests.cs`).

Кітапханада кіру нүктесі жоқ, оның әдістері тесттерден шақырылады.

## Талаптар

- .NET SDK 8.0 немесе одан жаңа нұсқа
- (қалауы бойынша) Visual Studio Code + C# Dev Kit кеңейтімі

## Іске қосу

```bash
dotnet restore
dotnet build
dotnet test
```

Күтілетін нәтиже: 16 тест орындалады, барлығы сәтті өтеді
(`Passed! - Failed: 0, Passed: 16, Skipped: 0`).

Толық журналмен іске қосу:

```bash
dotnet test -v normal
```

## Тесттердің қатені анықтайтынын тексеру

`Calculator/StringCalculator.cs` файлында `MaxValue` тұрақтысын
уақытша өзгертіңіз:

```csharp
private const int MaxValue = 999;   // 1000 орнына
```

`dotnet test` қайта іске қосылғанда
`Add_NumbersGreaterThan1000_AreIgnored("1000,1", 1001)` тесті өтпейді:
1001 күтілген, ал әдіс 1 қайтарады (Red кезеңі).
Мәнді 1000-ға қайтарғаннан кейін барлық 16 тест қайтадан өтеді (Green кезеңі).

## Тесттер құрылымы

| № | Тест | Не тексеріледі |
|---|------|----------------|
| 1 | Add_EmptyOrNull_ReturnsZero | бос жол және null → 0 |
| 2 | Add_SingleNumber_ReturnsThatNumber | бір сан |
| 3 | Add_SeveralNumbers_ReturnsSum | үтір арқылы бірнеше сан |
| 4 | Add_NewLineAsDelimiter_ReturnsSum | `\n` бөлгіш ретінде |
| 5 | Add_CustomDelimiter_ReturnsSum | `//;\n1;2` пайдаланушы бөлгіші |
| 6 | Add_NegativeNumbers_ThrowsWithAllNegativesInMessage | теріс сандар → ArgumentException |
| 7 | Add_NumbersGreaterThan1000_AreIgnored | 1000-нан үлкен сандар ескерілмейді |
| 8 | Add_LongDelimiter_ReturnsSum | `//[***]\n` ұзын бөлгіш |
| 9 | Add_MultipleDelimiters_ReturnsSum | `//[*][%%]\n` бірнеше бөлгіш |
| 10 | Add_InvalidInput_ThrowsFormatException | қате енгізу → FormatException |

Параметрленген `[TestCase]` жиынтықтарымен бірге барлығы 16 тест.

## .gitignore

`bin/` және `obj/` қалталары нәтижеге кірмейді.

---

## Непрерывная интеграция (Практическое задание 14)

Конвейер GitHub Actions: `.github/workflows/tests.yml`. Запускается при каждом `push` и `pull request`.

```
push / pull request
        │
        ▼
┌───────────────────────────┐     ┌────────────────────────────────────┐
│ smoke                     │ ──► │ regression                         │
│ restore → build →         │     │ restore → build →                  │
│ test (TestCategory=Smoke) │     │ test (TestCategory=Regression)     │
└───────────────────────────┘     │ + Coverlet → ReportGenerator →     │
                                  │ artifact "coverage-report"         │
                                  └────────────────────────────────────┘
```

Категории тестов (атрибут NUnit `[Category]`):

- `Smoke` — дымовые тесты основной функциональности (быстрый набор);
- `Regression` — полный регрессионный набор (все тесты).

Локальный запуск:

```bash
dotnet test --filter "TestCategory=Smoke"
dotnet test --filter "TestCategory=Regression" --collect:"XPlat Code Coverage"
```
