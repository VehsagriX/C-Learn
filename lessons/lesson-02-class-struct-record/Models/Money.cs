namespace Lesson02.Models;

public readonly record struct Money(decimal Amount, string Currency)
{

    public Money Add(Money other)
    {
        if (Currency != other.Currency)
        {
            throw new InvalidOperationException($"Нельзя сложить {Currency} Х {other.Currency}");
        }
        return new Money(Amount + other.Amount, Currency);
    }
    
    public Money Multiply(int quantity)
    {
        return new Money(Amount * quantity, Currency);
    }
    


}
