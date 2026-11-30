using MyApp;
using System.Security.Cryptography.X509Certificates;
using System.Xml.Linq;

namespace MyApp
{
    public abstract class Exployee
    {
        public string Name { get; set; }
        public abstract decimal CalculateSalary();

        public void PrintInfo()
        {
            Console.WriteLine($"{Name}:{CalculateSalary}");
        }
    }
    public interface IRemoteWork
    {
        void WorkFromHome();
    }

    public class Manager : Exployee, IRemoteWork
    {
        public override decimal CalculateSalary() => 100_000;

        public void WorkfromHome()
        {
            Console.WriteLine($"{Name} работает на дому!");
        }
    }
        public class Intern : Exployee
        {
            public override decimal CalculateSalary() => 30_000;
        }
}