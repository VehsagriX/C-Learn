
Dictionary<string, decimal> acc = new ();
acc["A"] = 100m;
acc["B"] = 200m;
acc["C"] = 300m;
Console.WriteLine($"{acc["A"]}");
acc["A"] += 250m;
Console.WriteLine($"{acc.Count}");
Console.WriteLine($"{acc["A"]}");




Dictionary<string, decimal> accounts = new ();
accounts["ACC-001"] = 1000m;
accounts["ACC-002"] = 500m;
accounts["ACC-003"] = 0;

decimal sumDo = 0m;
decimal sumAfter = 0m;

foreach (var account in accounts)
{
    sumDo += account.Value;
}
string[] transactions = ["ACC-002", "ACC-999", "ACC-001"];
foreach (var item in transactions)
{
    if (accounts.TryGetValue(item, out decimal value))
    {
        Console.WriteLine($"{item}: {value}");
    }
    else
    {
        Console.WriteLine($"{item}: Счет не найден");
    }
}
Console.WriteLine("-------------------------------------------------------------");
Console.WriteLine($"ACC-001 → ACC-002, 300: {Transfer(accounts, "ACC-001", "ACC-002", 300m)}");
Console.WriteLine($"ACC-002 → ACC-003, 800: {Transfer(accounts, "ACC-002", "ACC-003", 800m)}");
Console.WriteLine($"ACC-001 → ACC-999, 100: {Transfer(accounts, "ACC-001", "ACC-999", 100m)}");
Console.WriteLine($"ACC-003 → ACC-001, 1000: {Transfer(accounts, "ACC-003", "ACC-001", 1000m)}");
Console.WriteLine($"ACC-001 → ACC-001, 50: {Transfer(accounts, "ACC-001", "ACC-001", 50m)}");
Console.WriteLine($"ACC-999 → ACC-001, 10: {Transfer(accounts, "ACC-999", "ACC-001", 10m)}");
Console.WriteLine($"ACC-001 → ACC-003, -5: {Transfer(accounts, "ACC-001", "ACC-003", -5m)}");
Console.WriteLine("-------------------------------------------------------------");

foreach (var account in accounts)
{
    Console.WriteLine($"{account.Key}: {account.Value}");
    sumAfter += account.Value;
}

Console.WriteLine($"{sumDo}/{sumAfter}");


string[] accountsNumber = ["ACC-001", "ACC-002", "ACC-001", "ACC-003", "ACC-001"];
Dictionary<string, int> operationCounts = new();
foreach (var accNumber in accountsNumber)
{
    if (operationCounts.TryGetValue(accNumber, out var count))
    {
        operationCounts[accNumber] += 1;
    }
    else
    {
        operationCounts.Add(accNumber, 1); 
    }
}

foreach (var operation in operationCounts)
{
    Console.WriteLine($"{operation.Key}: {operation.Value}");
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



string Transfer(Dictionary<string, decimal> accounts, string fromId, string toId, decimal amount)
{
    if (fromId == toId)
    {
        return "Нельзя перевести на тот же счет";
    }

    if (!accounts.TryGetValue(fromId, out var fromBalance))
    {
       return "Счет отправителя не найден";
    }

    if (!accounts.ContainsKey(toId))
    {
        return "Счет получателя не найден";
    }

    string validTrans = ValidateTransfer(fromBalance, amount, false);
    
    if ( validTrans != "OK")
    {
        return validTrans;
    }
    accounts[fromId] -= amount;
    accounts[toId] += amount;
    return "OK";
}