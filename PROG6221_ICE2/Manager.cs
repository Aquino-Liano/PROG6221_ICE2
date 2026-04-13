using System;
using System.Collections.Generic;
using System.Text;

namespace PROG6221_ICE2
{
    internal class Manager : EmployeeBonus
    {
        private double baseSalary;
        private double leadershipBonus;

        // Manager constructor with base salary and leadership bonus initialization
        public Manager(string name, double salary, double bonus)
            : base(name)
        {
            baseSalary = salary;
            leadershipBonus = bonus;
        }

        public override double CalculateBonus()
        {
            return (baseSalary * 0.10) + leadershipBonus;
        }

        public override string GetPerformanceRating()
        {
            return "Excellent";
        }

        public double CalculateBonus(string level)
        {
            double bonus = CalculateBonus();
            Console.WriteLine($"{employeeName} ({level}) Bonus: {bonus}");
            return bonus;
        }
    }
}
