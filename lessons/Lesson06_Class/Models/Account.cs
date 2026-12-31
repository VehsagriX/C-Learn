namespace Lesson06_Clas.Models;

public class Account
{
    public string Id { get; }
    public decimal Balance { get; private set; }
    public bool IsBlocked { get; private set; }

    public int OperationCount { get; private set; }


    public Account(string id, decimal balance)
    {
        Id = id;
        Balance = balance;
        IsBlocked = false;
    }

    public Account(string id) : this(id, 0m)
    {
    }


    public string GetInfo()
    {
        return $"{Id} : {Balance} (заблокирован: {IsBlocked})";
    }

    public string ValidateWithdraw(decimal amount)
    {
        if (IsBlocked)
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

        if (amount > Balance)
        {
            return "Недостаточно средств";
        }


        return "OK";
    }

    public string ValidateDeposit(decimal amount)
    {
        if (IsBlocked)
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

        return "OK";
    }

    public string TransferTo(Account to, decimal amount)
    {
        if (to == this)
        {
            return "Нельзя перевести на тот же счёт";
        }

        string validateWithdraw = ValidateWithdraw(amount);
        if (validateWithdraw != "OK")
        {
            return validateWithdraw;
        }

        string validateDeposit = to.ValidateDeposit(amount);
        if (validateDeposit != "OK")
        {
            return  "Получатель: " + validateDeposit;
        }

        Withdraw(amount);
        to.Deposit(amount); 
        return "OK";
    }


    public string Deposit(decimal amount)
    {
        string validTrans = ValidateDeposit(amount);
        if (validTrans != "OK")
        {
            return validTrans;
        }

        OperationCount += 1;
        Balance += amount;
        return validTrans;
    }

    public string Withdraw(decimal amount)
    {
        string validTrans = ValidateWithdraw(amount);
        if (validTrans != "OK")
        {
            return validTrans;
        }

        OperationCount += 1;
        Balance -= amount;
        return validTrans;
    }

    public string Withdraw(decimal amount, decimal fee)
    {
        if (fee < 0)
        {
            return "Комиссия не может быть отрицательной";
        }

        return Withdraw(amount + fee);
    }

    public void Block()
    {
        IsBlocked = true;
    }

    public void Unblock()
    {
        IsBlocked = false;
    }
}