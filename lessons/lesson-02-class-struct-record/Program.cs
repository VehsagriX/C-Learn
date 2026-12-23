using Lesson02.Models;

Console.WriteLine("Hello, World!");



Money money = new Money(100, "RUB");
Money money2 = new Money(50, "RUB");
Money money3 = new Money(10, "USD");
Console.WriteLine(money.Add(money2));
try
{
Console.WriteLine(money.Add(money3));
    
}
catch (InvalidOperationException ex)
{
    Console.WriteLine(ex.Message);
}



