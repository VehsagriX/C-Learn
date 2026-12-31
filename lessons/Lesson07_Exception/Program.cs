string[] inputs = ["500", "abc", "-100", "250", "", "0"];
int errorCount = 0;
decimal sum = 0;
foreach (var input in inputs)
{
    try
    {
        decimal amount = ParseAmount(input);
        sum += amount;
        Console.WriteLine($"OK: {amount}");
    }
    catch (FormatException ex)
    {
        errorCount += 1;

        Console.WriteLine($"Формат: {ex.Message}");
    }
    catch (ArgumentException ex)
    {
        errorCount += 1;

        Console.WriteLine($"Сумма: {ex.Message}");
    }
    catch (Exception ex)
    {
        errorCount += 1;
        Console.WriteLine($"Непредвиденная ошибка {ex.Message}");
    }
    
}
Console.WriteLine($"Итог принято: {sum}, Ошибок: {errorCount}");



static decimal ParseAmount(string text)
{
    if (!decimal.TryParse(text, out decimal amount))
    {
        throw new FormatException($"Не число: '{text}'");
    }

    if (amount <= 0)
    {
        throw new ArgumentException($"Сумма должна быть больше 0: {amount}");
    }

    return amount;
} 