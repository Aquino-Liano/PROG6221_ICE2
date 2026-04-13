using System;
using System.Collections.Generic;
using System.Text;

namespace PROG6221_ICE2
{
    internal class Motorcycle : Vehicle
    {
        // Additional fields for discount threshold and rate
        private int discountThreshold;
        private double discountRate;

        // Motorcycle constructor with discount details initialization
        public Motorcycle(string regNo, string model, double baseRate, int threshold, double rate)
            : base(regNo, model, baseRate)
        {
            this.discountThreshold = threshold;
            this.discountRate = rate;
        }

        // Override the CalculateRentalCost method to apply discount for long rentals
        public override double CalculateRentalCost(int duration)
        {
            double cost = BaseRate * duration;

            if (duration > discountThreshold)
            {
                cost -= cost * discountRate;
            }

            return cost;
        }
    }
}