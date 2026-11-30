using ООП_5;

namespace MyApp
{
    class Program
    {
        static void Main(string[] args)
        {
            var manager = new Manager();
            manager Name = "Глеб";
            manager.PrintInfo();
            manager.WorkfromHome();

            var intern = new Intern();
            intern.Name = "Спанч-Боб";
            intern.PrintInfo();
        }
    }
}

public class BankAccount
{
    public decimal Balance { get; set; }
    public static double InterestRate {  get; set; }
    public BankAccount(decimal initialBalance)
    {
        Balance = initialBalance;
    }
}

    public void ApplyInterest()
    {
        Balance += Balance * (decimal)InterestRate;
    }
}

namespace MyApp
{
    class Program
    {
        static void Main(string[] args)
        {
            BankAccount.InterestRate = 0.05;

            BankAccount account1 = new BankAccount(1000m);
            BankAccount account2 = new BankAccount(5000m);

            account1.ApplyInterest();
            account2.ApplyInterest();

        }
    }
}