using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{

    public class Vehicle
    {
        public string PlateNumber { get; set; }
        public string VehicleType { get; set; }
        public double HourlyRate { get; set; }

        public Vehicle(string plateNumber, string vehicleType, double hourlyRate)
        {
            PlateNumber = plateNumber;
            VehicleType = vehicleType;
            HourlyRate = hourlyRate;
        }

        public string GetPlateNumber()
        {
            return PlateNumber;
        }
        public string GetVehicleType()
        {
            return VehicleType;
        }

        public double GetHourlyRate()
        {
            return HourlyRate;
        }

        public virtual void ManageParking()
        {
            Console.WriteLine($"Managing parking for a {VehicleType}.");
        }
    }

    public class Car : Vehicle
    {
        public Car(string plateNumber, double hourlyRate) : base(plateNumber, "Car", hourlyRate) { }

        public override void ManageParking()
        {
            Console.WriteLine($"Parking for car with the plate {PlateNumber}.");
        }
    }

    public class Motorcycle : Vehicle
    {
        public Motorcycle(string plateNumber, double hourlyRate) : base(plateNumber, "Motorcycle", hourlyRate) { }

        public override void ManageParking()
        {
            Console.WriteLine($"Parking for Motorcycle with the plate {PlateNumber}.");
        }
    }

    public class Truck : Vehicle
    {
        public Truck(string plateNumber, double hourlyRate) : base(plateNumber, "Truck", hourlyRate) { }

        public override void ManageParking()
        {
            Console.WriteLine($"Parking for Truck with the plate {PlateNumber}.");
        }
    }
}
    internal class Program
    {
        static void Main(string[] args)
        {
        }
    }
}
