using System;
using System.Collections.Generic;
using System.Text;

namespace PROG6221_ICE2
{
    internal class Car : Vehicle
    {
        // Addiional field for insurance fee
        private double insuranceFee;

        // Car constructor with insurance fee initialization
        public Car(string regNo, string model, double baseRate, double insuranceFee)
            : base(regNo, model, baseRate)
        {
            this.insuranceFee = insuranceFee;
        }

        // Override the CalculateRentalCost method to include insurance fee
        public override double CalculateRentalCost(int duration)
        {
            return (BaseRate * duration) + insuranceFee;
        }
    }
}