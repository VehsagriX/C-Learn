//for, for each

int maxAttempts = 3;

for (int i = 1; i <= maxAttempts; i++)
{
    Console.WriteLine($"Попытка {i} из {maxAttempts}");
}

bool stopped = false;

for (int i = 1; i <= maxAttempts; i++)
{
    Console.WriteLine($"Попытка {i} из {maxAttempts}, Введите код ответа:");
    string input = Console.ReadLine() ?? "";
    if (input == "")
    {
        Console.WriteLine("Выход из программы");
        stopped = true;
        break;
    }

    if (!int.TryParse(input, out int code))
    {
        Console.WriteLine("Это не число");
        continue;
    }

    if (code >= 200 && code <= 299)
    {
        Console.WriteLine("Успех");
        stopped = true;
        break;
    }
    else if (code == 429 || (code >= 500 && code <=599))
    {
        Console.WriteLine("Повторяем...");
    }
    else if (code >= 400 && code <= 499)
    {
        Console.WriteLine("Ошибка запроса, повторять бесполезно");
        stopped = true;
        break;
    }
    
    else
    {
        Console.WriteLine("Неизвестный код");
    }
}

if (!stopped)
{
    Console.WriteLine("Все попытки исчерпаны");
}