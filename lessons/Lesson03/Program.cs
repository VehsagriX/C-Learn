
Console.WriteLine("Введите код ответа:");
string input = Console.ReadLine()?? "";

if (int.TryParse(input, out int number))
{
    string text = number switch
    {
        >= 200 and < 300 => "Успех, ничего не делаем",
        429 => "Подождать и повторить",
        > 399 and <= 499 => "Ошибка в запросе, НЕ повторять",
        > 499 and <= 599 => "Сбой сервера, повторить",
        _ => "Неизвестный код"
    };
    Console.WriteLine($"{number} код: {text}");
}
else
{
    Console.WriteLine("Это не число");
}