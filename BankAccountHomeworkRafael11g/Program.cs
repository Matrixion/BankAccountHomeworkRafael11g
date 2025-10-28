using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAccountHomeworkRafael11g
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string ownerName;
            double balance;
            string iban;

            Console.Write("Enter owner name: ");
            ownerName = Console.ReadLine();

            Console.Write("Enter balance: ");
            while (!double.TryParse(Console.ReadLine(), out balance))
            {
                Console.Write("Try Again: ");
            }

            Console.Write("Enter IBAN: ");
            iban = Console.ReadLine();

            try
            {
                BankAccount account = new BankAccount(ownerName, balance, iban);
                Console.WriteLine("Bank account created");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"{ex.Message}");
            }

            Console.WriteLine();

            Console.WriteLine("Bank account information:");
            Console.WriteLine($"Owner Name: {ownerName}");
            Console.WriteLine($"Balance: {balance}");
            Console.WriteLine($"IBAN: {iban}");

            Console.WriteLine();

            Console.WriteLine("Press Enter to exit...");

            Console.ReadLine();
        }
    }
}
