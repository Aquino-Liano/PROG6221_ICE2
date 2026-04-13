using System;
using System.Collections.Generic;
using System.Text;

namespace PROG6221_ICE2
{
    internal class Vehicle
    {
        private string registrationNumber;
        private string model;
        private double baseRate;
        
        // used to access private fields
        public string RegistrationNumber
        {
            get { return registrationNumber; }
            set { registrationNumber = value; }
        }

        public string Model
        {
            get { return model; }
            set { model = value; }
        }

        public double BaseRate
        {
            get { return baseRate; }
            set { baseRate = value; }
        }

        // vehicle construstor with details initialization
        public Vehicle(string regNo, string model, double baseRate)
        {
            this.registrationNumber = regNo;
            this.model = model;
            this.baseRate = baseRate;
        }

        public virtual double CalculateRentalCost(int duration)
        {
            return baseRate * duration;
        }

        public void DisplayInfo(string format)
        {
            if (format == "Short")
            {
                Console.WriteLine($"Vehicle: {model}");
            }
            else if (format == "Full")
            {
                Console.WriteLine($"Registration: {registrationNumber}, Model: {model}, Base Rate: {baseRate}");
            }
        }
    }
}
