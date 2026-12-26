
decimal[] amounts = [100m, 200m, 300m];
amounts[1] = 101m;
Console.WriteLine(amounts.Length);
//Console.WriteLine(amounts[3]);

decimal balance = 1000m;

decimal[] amountsTest = [300m, -50m, 200000m, 800m, 500m];

List<decimal> history = [];
List<string> rejected = [];
bool isBlocked = false;

foreach (var amount in amountsTest)
{
    string validTrans = ValidateTransfer(balance, amount, isBlocked);
    if (validTrans == "OK")
    {
        history.Add(amount);
        balance = Withdraw(balance, amount);
        
    }
    else
    {
        string addRejected = $"{amount}: {validTrans}";
        rejected.Add(addRejected);
    }
}

Console.WriteLine($"Успешно: {history.Count} -> {string.Join(", ", history)}");

Console.WriteLine($"Отказано: {rejected.Count}");
foreach (var item in rejected)
{
    Console.WriteLine(item);
}

decimal sum = 0m;

foreach (var item in history)
{
    sum += item;
}
Console.WriteLine($"Списано всего: {sum}");
Console.WriteLine($"Итоговый баланс: {balance}");


string ValidateTransfer(decimal balance, decimal amount, bool isBlocked)
{
    if (isBlocked)
    {
        return "Счет заблокирован";
    }

    if (amount <= 0)
    {
        return "Сумма должна быть больше нуля";
    }

    if (amount > 100000)
    {
        return "Превышен лимит одной операции";
    }

    if (amount > balance)
    {
        return "Недостаточно средств";
    }

    return "OK";
}


decimal Withdraw(decimal balance, decimal amount)
{
    return balance - amount;
}