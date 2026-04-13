using System;
using System.Collections.Generic;
using System.Text;

namespace PROG6221_ICE2
{
    internal class EmployeeBonus
    {
        protected string employeeName;

        public EmployeeBonus(string name)
        {
            employeeName = name;
        }

        public virtual double CalculateBonus()
        {
            return 0.0;
        }

        public virtual string GetPerformanceRating()
        {
            return "Not Rated";
        }

        public void DisplayBonusInfo()
        {
            Console.WriteLine($"Name: {employeeName}, Bonus: {CalculateBonus()}, Rating: {GetPerformanceRating()}");
        }
    }
}
