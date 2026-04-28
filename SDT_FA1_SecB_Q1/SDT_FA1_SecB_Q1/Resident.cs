using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SDT_FA1_SecB_Q1
{
    class Resident
    {
        public string Name;
        public string Address;
        public string AccountNumber;
        public double MonthlyUtilityUsage;

        public Resident(string name, string address, string accountNumber, double monthlyUtilityUsage)
        {
            Name = name;
            Address = address;
            AccountNumber = accountNumber;
            MonthlyUtilityUsage = monthlyUtilityUsage;
        }
    }
}
