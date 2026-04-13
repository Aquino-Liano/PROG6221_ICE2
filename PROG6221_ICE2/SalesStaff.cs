using System;
using System.Collections.Generic;
using System.Text;

namespace PROG6221_ICE2
{
    internal class SalesStaff : EmployeeBonus
    {
        private double totalSales;
        private double commissionRate;

        // SalesStaff constructor with total sales and commission rate initialization
        public SalesStaff(string name, double sales, double rate)
            : base(name)
        {
            totalSales = sales;
            commissionRate = rate;
        }

        public override double CalculateBonus()
        {
            return totalSales * commissionRate;
        }

        public override string GetPerformanceRating()
        {
            if (totalSales > 150000)
                return "Outstanding";
            else
                return "Good";
        }

        public double CalculateBonus(string level)
        {
            double bonus = CalculateBonus();
            Console.WriteLine($"{employeeName} ({level}) Bonus: {bonus}");
            return bonus;
        }
    }
}
