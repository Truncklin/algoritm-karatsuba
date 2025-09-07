using NUnit.Framework;
using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Numerics;
using NUnit.Framework.Legacy;

[TestFixture]
public class ConsoleIntegrationTests
{
    private string _consoleAppPath;
    private Process _process;

    [SetUp]
    public void Setup()
    {
        // Путь к скомпилированному приложению
        _consoleAppPath = System.Reflection.Assembly.GetExecutingAssembly().Location;
        _consoleAppPath = _consoleAppPath.Replace(".dll", ".exe");
    }

    [TearDown]
    public void TearDown()
    {
        _process?.Close();
    }

    private string RunConsoleAppWithInput(string input)
    {
        return RunConsoleAppWithArguments(null, input);
    }

    private string RunConsoleAppWithArguments(string arguments, string input = null)
    {
        ProcessStartInfo startInfo = new ProcessStartInfo
        {
            FileName = _consoleAppPath,
            Arguments = arguments,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardInput = true,
            RedirectStandardError = true,
            CreateNoWindow = true
        };

        _process = new Process { StartInfo = startInfo };
        _process.Start();

        if (!string.IsNullOrEmpty(input))
        {
            _process.StandardInput.WriteLine(input);
            _process.StandardInput.Close();
        }

        string output = _process.StandardOutput.ReadToEnd();
        string error = _process.StandardError.ReadToEnd();
        
        _process.WaitForExit(5000); // Таймаут 5 секунд

        if (!string.IsNullOrEmpty(error))
        {
            throw new Exception($"Ошибка при выполнении: {error}");
        }

        return output.Trim();
    }

    // Тест 1: Базовые случаи через аргументы командной строки
    [Test]
    [TestCase("2", "3", "6")]
    [TestCase("10", "10", "100")]
    [TestCase("123", "456", "56088")]
    [TestCase("999", "999", "998001")]
    public void Multiply_WithCommandLineArgs_ReturnsCorrectResult(string a, string b, string expected)
    {
        // Arrange & Act
        string arguments = $"\"{a}\" \"{b}\"";
        string result = RunConsoleAppWithArguments(arguments);

        // Assert
        Assert.That(result, Is.EqualTo(expected));
    }

    // Тест 2: Интерактивный режим с вводом через stdin
    [Test]
    [TestCase("2", "3", "6")]
    [TestCase("10", "10", "100")]
    public void Multiply_InteractiveMode_ReturnsCorrectResult(string a, string b, string expected)
    {
        // Arrange
        string input = $"{a}\n{b}";

        // Act
        string output = RunConsoleAppWithInput(input);

        // Assert
        StringAssert.Contains($"Результат: {expected}", output);
    }

    // Тест 3: Большие числа (проверка против BigInteger)
    [Test]
    public void Multiply_LargeNumbers_MatchesExpected()
    {
        // Arrange
        string a = "12345678901234567890";
        string b = "98765432109876543210";
        
        BigInteger expected = BigInteger.Parse(a) * BigInteger.Parse(b);

        // Act
        string arguments = $"\"{a}\" \"{b}\"";
        string result = RunConsoleAppWithArguments(arguments);

        // Assert
        Assert.That(result, Is.EqualTo(expected.ToString()));
    }

    // Тест 4: 100-значные числа (основная задача)
    [Test]
    public void Multiply_100DigitNumbers_ReturnsCorrectResult()
    {
        // Arrange
        string a = "1234567890123456789012345678901234567890123456789012345678901234567890123456789012345678901234567890";
        string b = "9876543210987654321098765432109876543210987654321098765432109876543210987654321098765432109876543210";
        
        BigInteger expected = BigInteger.Parse(a) * BigInteger.Parse(b);

        // Act
        string arguments = $"\"{a}\" \"{b}\"";
        string result = RunConsoleAppWithArguments(arguments);

        // Assert
        Assert.That(result, Is.EqualTo(expected.ToString()));
    }

    // Тест 5: Обработка нулей
    [Test]
    [TestCase("0", "123456789", "0")]
    [TestCase("123456789", "0", "0")]
    [TestCase("0", "0", "0")]
    public void Multiply_WithZero_ReturnsZero(string a, string b, string expected)
    {
        // Act
        string arguments = $"\"{a}\" \"{b}\"";
        string result = RunConsoleAppWithArguments(arguments);

        // Assert
        Assert.That(result, Is.EqualTo(expected));
    }

    // Тест 6: Производительность (должен завершиться за разумное время)
    [Test]
    [Timeout(3000)] // 3 секунды максимум
    public void Multiply_100DigitNumbers_PerformanceTest()
    {
        // Arrange
        string a = new string('9', 100);
        string b = new string('9', 100);

        // Act & Assert (тест упадет если превысит таймаут)
        string arguments = $"\"{a}\" \"{b}\"";
        string result = RunConsoleAppWithArguments(arguments);

        // Дополнительная проверка
        BigInteger expected = BigInteger.Parse(a) * BigInteger.Parse(b);
        Assert.That(result, Is.EqualTo(expected.ToString()));
    }

    // Тест 7: Обработка ошибок (некорректный ввод)
    [Test]
    public void Multiply_InvalidInput_ShowsErrorMessage()
    {
        // Arrange
        string input = "not_a_number\n123";

        // Act
        string output = RunConsoleAppWithInput(input);

        // Assert
        StringAssert.Contains("Ошибка", output);
    }

    // Тест 8: Пограничные случаи
    [Test]
    [TestCase("1", "1", "1")]
    [TestCase("9999999999", "1", "9999999999")]
    [TestCase("10000000000", "10000000000", "100000000000000000000")]
    public void Multiply_EdgeCases_ReturnsCorrectResult(string a, string b, string expected)
    {
        // Act
        string arguments = $"\"{a}\" \"{b}\"";
        string result = RunConsoleAppWithArguments(arguments);

        // Assert
        Assert.That(result, Is.EqualTo(expected));
    }

    // Тест 9: Очень большие числа (больше 100 цифр)
    [Test]
    public void Multiply_VeryLargeNumbers_ReturnsCorrectResult()
    {
        // Arrange
        string a = new string('9', 200);
        string b = new string('1', 200);
        
        BigInteger expected = BigInteger.Parse(a) * BigInteger.Parse(b);

        // Act
        string arguments = $"\"{a}\" \"{b}\"";
        string result = RunConsoleAppWithArguments(arguments);

        // Assert
        Assert.That(result, Is.EqualTo(expected.ToString()));
    }

    // Тест 10: Проверка коммутативности через консоль
    [Test]
    public void Multiply_IsCommutative_ConsoleTest()
    {
        // Arrange
        string a = "12345678901234567890";
        string b = "98765432109876543210";

        // Act
        string result1 = RunConsoleAppWithArguments($"\"{a}\" \"{b}\"");
        string result2 = RunConsoleAppWithArguments($"\"{b}\" \"{a}\"");

        // Assert
        Assert.That(result1, Is.EqualTo(result2));
    }
}