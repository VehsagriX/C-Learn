

using Lesson06_Clas.Models;

Account acc1 = new Account("Acc-001", 1000m);

Account acc2 = new Account("Acc-002", 500m);

Console.WriteLine(acc1.Deposit(500m));
Console.WriteLine(acc1.GetInfo());
Console.WriteLine(acc1.Deposit(-100m));
Console.WriteLine(acc1.GetInfo());
Console.WriteLine(acc1.Withdraw(2000m));
Console.WriteLine(acc1.GetInfo());
Console.WriteLine(acc1.Withdraw(300m));
Console.WriteLine(acc1.GetInfo());
acc1.Block();
Console.WriteLine(acc1.GetInfo());
Console.WriteLine(acc1.Withdraw(100m));
Console.WriteLine(acc1.GetInfo());
Console.WriteLine(acc2.GetInfo());

// ===== Свои тесты: граничные и «ломающие» случаи =====
Console.WriteLine();
Console.WriteLine("=== Тесты ===");

// Второй счёт не изменился от операций с первым
Check("ACC-002 не изменился", acc2.Balance == 500m);

// Пополнение больше баланса — разрешено (тот самый баг)
Account t1 = new Account("T-1", 100m);
Check("Deposit 5000 при балансе 100 -> OK", t1.Deposit(5000m) == "OK");
Check("  баланс стал 5100", t1.Balance == 5100m);

// Граница: списать ровно весь баланс — можно
Account t2 = new Account("T-2", 300m);
Check("Withdraw ровно весь баланс -> OK", t2.Withdraw(300m) == "OK");
Check("  баланс стал 0", t2.Balance == 0m);

// Граница: на копейку больше баланса — нельзя
Account t3 = new Account("T-3", 300m);
Check("Withdraw 300.01 при 300 -> отказ", t3.Withdraw(300.01m) == "Недостаточно средств");
Check("  баланс не изменился", t3.Balance == 300m);

// Ноль — не операция
Check("Deposit 0 -> отказ", t3.Deposit(0m) == "Сумма должна быть больше нуля");
Check("Withdraw 0 -> отказ", t3.Withdraw(0m) == "Сумма должна быть больше нуля");

// Лимит: ровно 100 000 можно, 100 000.01 — нельзя
Account t4 = new Account("T-4", 500_000m);
Check("Withdraw ровно 100 000 -> OK", t4.Withdraw(100_000m) == "OK");
Check("Withdraw 100 000.01 -> лимит", t4.Withdraw(100_000.01m) == "Превышен лимит одной операции");
Check("Deposit 100 000.01 -> лимит", t4.Deposit(100_000.01m) == "Превышен лимит одной операции");
Check("  баланс 400 000 (отказы не списали)", t4.Balance == 400_000m);

// Заблокированный счёт: и пополнение, и списание запрещены, баланс не меняется
Account t5 = new Account("T-5", 1000m);
t5.Block();
Check("Blocked: Deposit -> отказ", t5.Deposit(100m) == "Счет заблокирован");
Check("Blocked: Withdraw -> отказ", t5.Withdraw(100m) == "Счет заблокирован");
Check("  баланс 1000", t5.Balance == 1000m);

// Порядок проверок: заблокирован + отрицательная сумма -> причина «заблокирован»
Check("Blocked + сумма -5 -> «заблокирован»", t5.Withdraw(-5m) == "Счет заблокирован");

//acc1.Balance = -1000m;


Account acc3 = new Account("Acc-003", 1000m);


acc3.Deposit(500m);
Check("Новый счёт + 1 пополнение -> счётчик 1", acc3.OperationCount == 1);

acc3.Withdraw(2000m); 
Check("Счет не поменялся, счетчик -> 1 ", acc3.OperationCount == 1);


acc3.Block();
acc3.Deposit(100m);
Check("Счет не поменялся, счетчик -> 1 ", acc3.OperationCount == 1);

acc3.Unblock();
acc3.Withdraw(300m);
Check("Новый счёт + 1 пополнение -> счётчик 2", acc3.OperationCount == 2);


Console.WriteLine($"Итог: балансе {acc3.Balance}, OperationCount = {acc3.OperationCount}");

// Простейший помощник для тестов: печатает PASS или FAIL
static void Check(string name, bool passed)
{
    
    string status = passed ? "PASS" : "FAIL";
    
    Console.WriteLine($"[{status}] {name}");
}




Console.WriteLine();
Console.WriteLine("=== Тесты 2 ===");

Account acc10 = new Account("Acc-010");
Console.WriteLine($"ID: {acc10.Id}, Balance: {acc10.Balance}, Счетчик: {acc10.OperationCount}");


Console.WriteLine(acc10.Withdraw(1m));
Console.WriteLine($"ID: {acc10.Id}, Balance: {acc10.Balance}, Счетчик: {acc10.OperationCount}");

Account acc11 = new Account("Acc-011", 1000m);
Console.WriteLine($"ID: {acc11.Id}, Balance: {acc11.Balance}, Счетчик: {acc11.OperationCount}");

Console.WriteLine(acc11.Withdraw(100m, 10m));
Console.WriteLine($"ID: {acc11.Id}, Balance: {acc11.Balance}, Счетчик: {acc11.OperationCount}");


Console.WriteLine(acc11.Withdraw(880m, 20m));
Console.WriteLine($"ID: {acc11.Id}, Balance: {acc11.Balance}, Счетчик: {acc11.OperationCount}");


Console.WriteLine(acc11.Withdraw(100m, -5m));
Console.WriteLine($"ID: {acc11.Id}, Balance: {acc11.Balance}, Счетчик: {acc11.OperationCount}");


Console.WriteLine(acc11.Withdraw(100m));
Console.WriteLine($"ID: {acc11.Id}, Balance: {acc11.Balance}, Счетчик: {acc11.OperationCount}");


Console.WriteLine();
Console.WriteLine("=== Тесты 3 ===");

Account a = new Account("Acc-020", 1000m);
Account b = new Account("Acc-021", 500m);
Account c = new Account("Acc-022", 300m);
c.Block();

Console.WriteLine($"Balance a: {a.Balance}, Balance b: {b.Balance}, Balance c: {c.Balance}");
Console.WriteLine();
Console.WriteLine(a.TransferTo(b, 300m));
Console.WriteLine($"Balance a: {a.Balance}, Balance b: {b.Balance}, Balance c: {c.Balance}");
Console.WriteLine();
Console.WriteLine(a.TransferTo(a, 100m));
Console.WriteLine($"Balance a: {a.Balance}, Balance b: {b.Balance}, Balance c: {c.Balance}");
Console.WriteLine();
Console.WriteLine(a.TransferTo(b, 5000m));
Console.WriteLine($"Balance a: {a.Balance}, Balance b: {b.Balance}, Balance c: {c.Balance}");
Console.WriteLine();
Console.WriteLine(a.TransferTo(c, 100m));
Console.WriteLine($"Balance a: {a.Balance}, Balance b: {b.Balance}, Balance c: {c.Balance}");
Console.WriteLine();
Console.WriteLine(b.TransferTo(a, 0m));
Console.WriteLine($"Balance a: {a.Balance}, Balance b: {b.Balance}, Balance c: {c.Balance}");
Console.WriteLine();
Console.WriteLine(c.TransferTo(a, 100m));
Console.WriteLine($"Balance a: {a.Balance}, Balance b: {b.Balance}, Balance c: {c.Balance}");
Console.WriteLine();

Console.WriteLine($"Сумма всех балансов {a.Balance + b.Balance + c.Balance}");
Console.WriteLine($"Счетчик a: {a.OperationCount}, b: {b.OperationCount}, c: {c.OperationCount}");
