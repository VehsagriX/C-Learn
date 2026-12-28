namespace Lesson06_Clas.Models;

public class Account
{
    public string Id;
    public decimal Balance;
    public bool IsBlocked;

    public Account(string id, decimal balance)
    {
        Id = id;
        Balance = balance;
        IsBlocked = false;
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



    public string Deposit(decimal amount)
    {
        string validTrans = ValidateDeposit(amount);
        if (validTrans != "OK")
        {
            return validTrans;
        }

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

        Balance -= amount;
        return validTrans;
    }

    public void Block()
    {
        IsBlocked = true;
    }
}