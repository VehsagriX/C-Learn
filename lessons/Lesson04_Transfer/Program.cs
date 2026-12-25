decimal[] chekAmounts = [100m, 0m, -5m, 1000000m, 1000001m];


foreach (var amount in chekAmounts)
{
    Console.WriteLine($"IsValidAmount({amount}): {IsValidAmount(amount)}");
}

decimal balance = 1000m;
decimal[] withdrawals = [300m, -50m, 200000m, 800m, 500m];
bool isBlocked = false;


foreach (var amount in withdrawals)
{
    string validateResult = ValidateTransfer(balance, amount, isBlocked);
    if (validateResult == "OK")
    {
        balance = WithDraw(balance, amount);
        Console.WriteLine($"Списано {amount}, остаток {balance}");
    }
    else
    {
        Console.WriteLine($"Отказ ({amount}): {validateResult}");
    }
}


Console.WriteLine(ValidateTransfer(1000m, 100m, true));
Console.WriteLine($"Итоговый баланс: {balance}");

bool IsValidAmount(decimal amount)
{
    return amount > 0 && amount <= 1_000_000;
}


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


decimal WithDraw(decimal balance, decimal amount)
{
    return balance - amount;
}