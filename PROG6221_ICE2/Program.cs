namespace PROG6221_ICE2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Question1_VehicleRental();
            Console.WriteLine();
            Question2_EmployeeBonus();
        }

        static void Question1_VehicleRental()
        {
            Console.WriteLine("Question1 " +
                "n/Vehicle Rental System ");

            Car car = new Car("ABC123", "Toyota Corolla", 50, 20);
            Motorcycle bike = new Motorcycle("XYZ789", "Honda CB500", 15, 5, 0.10);

            double carCost = car.CalculateRentalCost(7);
            double bikeCost = bike.CalculateRentalCost(8);

            Console.WriteLine("Car Rental Cost (7 days): " + carCost);
            Console.WriteLine("Motorcycle Rental Cost (8 hours): " + bikeCost);

            Console.WriteLine("\nCar Info ");
            car.DisplayInfo("Short");
            car.DisplayInfo("Full");

            Console.WriteLine("\nMotorcycle Info ");
            bike.DisplayInfo("Short");
            bike.DisplayInfo("Full");
        }

        static void Question2_EmployeeBonus()
        {
            Console.WriteLine("Question2 " +
                "n/Employee Bonus System ");

            EmployeeBonus[] employees = new EmployeeBonus[3];

            employees[0] = new Manager("Alice", 60000, 5000);
            employees[1] = new Manager("Bob", 75000, 7000);
            employees[2] = new SalesStaff("Carol", 200000, 0.05);

            foreach (EmployeeBonus emp in employees)
            {
                emp.DisplayBonusInfo();

                if (emp is Manager m)
                    m.CalculateBonus("Annual");
                else if (emp is SalesStaff s)
                    s.CalculateBonus("Annual");

                Console.WriteLine();
            }
        }
    }
}
