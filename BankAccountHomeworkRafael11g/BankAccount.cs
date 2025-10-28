using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAccountHomeworkRafael11g
{
    internal class BankAccount
    {
        private string ownerName;
        private double balance;
        private string iban;

        public string OwnerName
        {
            get { return ownerName; }
            set 
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Owner name cannot be null or empty");
                }
                ownerName = value;
            }
        }

        public double Balance
        {
            get { return balance; }
            private set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Balance cannot be negative");
                }
                balance = value;
            }
        }

        public string Iban
        {
            get { return iban; }
            set
            {
                if (value.Length != 22)
                {
                    throw new ArgumentException("IBAN must be 22 symbols long");
                }
                iban = value;
            }
        }

        public BankAccount(string ownerName, double initialBalance, string iban)
        {
            OwnerName = ownerName;
            Balance = initialBalance;
            Iban = iban;
        }
    }
}
