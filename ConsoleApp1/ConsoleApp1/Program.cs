using System;
using System.Collections.Generic;
using System.Linq;

namespace ConsoleApp1
{
    public class Vehicle
    {
        private string plateNumber;
        private string vehicleType;
        private double hourlyRate;

        public Vehicle(string plateNumber, string vehicleType, double hourlyRate)
        {
            this.plateNumber = plateNumber;
            this.vehicleType = vehicleType;
            this.hourlyRate = hourlyRate;
        }

        public string GetPlateNumber() => plateNumber;
        public void SetPlateNumber(string plateNumber) => this.plateNumber = plateNumber;

        public string GetVehicleType() => vehicleType;
        public void SetVehicleType(string vehicleType) => this.vehicleType = vehicleType;

        public double GetHourlyRate() => hourlyRate;
        public void SetHourlyRate(double hourlyRate) => this.hourlyRate = hourlyRate;

        public virtual void ManageParking() => Console.WriteLine($"Managing parking for a {vehicleType}.");
    }

    public class Car : Vehicle
    {
        public Car(string plateNumber, double hourlyRate) : base(plateNumber, "Car", hourlyRate) { }

        public override void ManageParking() => Console.WriteLine($"Parking for car with the plate {GetPlateNumber()}.");
    }

    public class Motorcycle : Vehicle
    {
        public Motorcycle(string plateNumber, double hourlyRate) : base(plateNumber, "Motorcycle", hourlyRate) { }

        public override void ManageParking() => Console.WriteLine($"Parking for Motorcycle with the plate {GetPlateNumber()}.");
    }

    public class Truck : Vehicle
    {
        public Truck(string plateNumber, double hourlyRate) : base(plateNumber, "Truck", hourlyRate) { }

        public override void ManageParking() => Console.WriteLine($"Parking for Truck with the plate {GetPlateNumber()}.");
    }

    public class ParkingTicket
    {
        private DateTime entryTime;
        private DateTime exitTime;
        private Vehicle vehicle;

        public ParkingTicket(Vehicle vehicle)
        {
            this.vehicle = vehicle;
        }

        public DateTime GetEntryTime() => entryTime;
        public void SetEntryTime(DateTime time) => entryTime = time;

        public DateTime GetExitTime() => exitTime;
        public void SetExitTime(DateTime time) => exitTime = time;

        public double CalculateParkingDuration()
        {
            DateTime actualExit = exitTime != default(DateTime) ? exitTime : DateTime.Now;
            TimeSpan duration = actualExit - entryTime;
            return duration.TotalHours > 0 ? duration.TotalHours : 0;
        }

        public double CalculateParkingFee() => CalculateParkingDuration() * vehicle.GetHourlyRate();

        public void DisplayTicketInfo()
        {
            DateTime actualExit = exitTime != default(DateTime) ? exitTime : DateTime.Now;
            TimeSpan duration = actualExit - entryTime;
            int hours = (int)duration.TotalHours;
            int minutes = duration.Minutes;
            Console.WriteLine($"Parking Ticket Details for {vehicle.GetPlateNumber()} ({vehicle.GetVehicleType()}):");
            Console.WriteLine($"Entry Time: {entryTime}");
            Console.WriteLine($"Exit Time: {actualExit}");
            Console.WriteLine($"Parking Duration: {hours} hours {minutes} minutes");
            Console.WriteLine($"Parking Fee: {CalculateParkingFee():C2}");
        }

        public string GetPlateNumber() => vehicle.GetPlateNumber();
    }

    public class ParkingSlot
    {
        private int slotNumber;
        private bool isOccupied;
        private Vehicle assignedVehicle;
        private double extraFee;
        private string slotType;

        public ParkingSlot(int slotNumber, string slotType, double extraFee = 0)
        {
            this.slotNumber = slotNumber;
            this.slotType = slotType;
            this.extraFee = extraFee;
            isOccupied = false;
            assignedVehicle = null;
        }

        public int GetSlotNumber() => slotNumber;
        public void SetSlotNumber(int slotNumber) => this.slotNumber = slotNumber;

        public bool IsAvailable() => !isOccupied;

        public virtual void AssignVehicle(Vehicle vehicle)
        {
            if (IsAvailable())
            {
                assignedVehicle = vehicle;
                isOccupied = true;
                Console.WriteLine($"Vehicle {vehicle.GetPlateNumber()} assigned to slot {slotNumber}.");
            }
            else
            {
                Console.WriteLine($"Slot {slotNumber} is already occupied.");
            }
        }

        public void RemoveVehicle()
        {
            if (isOccupied)
            {
                Console.WriteLine($"Vehicle {assignedVehicle.GetPlateNumber()} removed from slot {slotNumber}.");
                assignedVehicle = null;
                isOccupied = false;
            }
            else
            {
                Console.WriteLine($"Slot {slotNumber} is already empty.");
            }
        }

        public void DisplaySlotStatus()
        {
            string status = isOccupied ? $"Occupied by {assignedVehicle.GetPlateNumber()}" : "Available";
            Console.WriteLine($"Slot {slotNumber} ({slotType}): {status}");
        }

        public virtual double GetSlotExtraFee() => extraFee;
        public void SetSlotExtraFee(double extraFee) => this.extraFee = extraFee;

        public string GetSlotType() => slotType;

        public bool IsOccupiedBy(string plateNumber)
        {
            return isOccupied && assignedVehicle != null && assignedVehicle.GetPlateNumber() == plateNumber;
        }
    }

    public class RegularSlot : ParkingSlot
    {
        public RegularSlot(int slotNumber) : base(slotNumber, "Regular") { }

        public override void AssignVehicle(Vehicle vehicle)
        {
            if (vehicle.GetVehicleType() == "Car" || vehicle.GetVehicleType() == "Motorcycle" || vehicle.GetVehicleType() == "Truck")
            {
                base.AssignVehicle(vehicle);
            }
            else
            {
                Console.WriteLine($"Slot {GetSlotNumber()} is only for standard vehicles.");
            }
        }
    }

    // VIP Slot Class
    public class VIPSlot : ParkingSlot
    {
        public VIPSlot(int slotNumber, double extraFee = 10) : base(slotNumber, "VIP", extraFee) { }

        public override void AssignVehicle(Vehicle vehicle)
        {
            if (vehicle.GetVehicleType() == "Car")
            {
                base.AssignVehicle(vehicle);
            }
            else
            {
                Console.WriteLine($"Slot {GetSlotNumber()} is reserved for VIP Cars only.");
            }
        }

        public override double GetSlotExtraFee() => base.GetSlotExtraFee() + 5; // Additional fee for VIP services
    }

    // Electric Slot Class
    public class ElectricSlot : ParkingSlot
    {
        public ElectricSlot(int slotNumber, double extraFee = 20) : base(slotNumber, "Electric", extraFee) { }

        public override void AssignVehicle(Vehicle vehicle)
        {
            if (vehicle.GetVehicleType() == "Car" && vehicle is ElectricVehicle)
            {
                base.AssignVehicle(vehicle);
                Console.WriteLine("Electric vehicle is charging.");
            }
            else
            {
                Console.WriteLine($"Slot {GetSlotNumber()} is for electric vehicles only.");
            }
        }

        public override double GetSlotExtraFee() => base.GetSlotExtraFee() + 10; // Extra fee for charging service
    }

    // Electric Vehicle Class (used in ElectricSlot)
    public class ElectricVehicle : Car
    {
        public ElectricVehicle(string plateNumber, double hourlyRate) : base(plateNumber, hourlyRate) { }

        public override void ManageParking()
        {
            Console.WriteLine($"Electric vehicle with plate {GetPlateNumber()} is being charged.");
        }
    }

    public class ParkingManager
    {
        private List<ParkingSlot> parkingSlots;
        private List<ParkingTicket> parkingTickets;
        private List<Vehicle> parkedVehicles;

        public ParkingManager()
        {
            parkingSlots = new List<ParkingSlot>();
            parkingTickets = new List<ParkingTicket>();
            parkedVehicles = new List<Vehicle>();
        }

        public void ParkVehicle(Vehicle vehicle)
        {
            var slot = AssignParkingSlot(vehicle);
            if (slot != null)
            {
                Console.WriteLine($"Vehicle {vehicle.GetPlateNumber()} parked.");
                parkedVehicles.Add(vehicle);
            }
        }

        public void RemoveVehicle(string plateNumber)
        {
            var ticket = FindTicketByPlate(plateNumber);
            if (ticket != null)
            {
                ticket.SetExitTime(DateTime.Now);
                ticket.DisplayTicketInfo();

                foreach (var slot in parkingSlots)
                {
                    if (slot.IsOccupiedBy(plateNumber))
                    {
                        slot.RemoveVehicle();
                        break;
                    }
                }

                parkedVehicles.RemoveAll(v => v.GetPlateNumber() == plateNumber);
            }
            else
            {
                Console.WriteLine("Vehicle not found.");
            }
        }

        public ParkingSlot AssignParkingSlot(Vehicle vehicle)
        {
            foreach (var slot in parkingSlots)
            {
                if (slot.IsAvailable())
                {
                    slot.AssignVehicle(vehicle);
                    var ticket = new ParkingTicket(vehicle);
                    ticket.SetEntryTime(DateTime.Now);
                    parkingTickets.Add(ticket);
                    return slot;
                }
            }
            Console.WriteLine("No available slots.");
            return null;
        }

        public double CalculateFees(string plateNumber)
        {
            var ticket = FindTicketByPlate(plateNumber);
            if (ticket != null)
            {
                return ticket.CalculateParkingFee();
            }
            return 0;
        }

        public void ViewAvailableSlots()
        {
            foreach (var slot in parkingSlots)
            {
                slot.DisplaySlotStatus();
            }
        }

        public void ViewParkingHistory()
        {
            foreach (var ticket in parkingTickets)
            {
                ticket.DisplayTicketInfo();
            }
        }

        public ParkingTicket FindTicketByPlate(string plateNumber)
        {
            return parkingTickets.Find(ticket => ticket.GetPlateNumber() == plateNumber);
        }

        public ParkingSlot FindSlotByNumber(int slotNumber)
        {
            return parkingSlots.Find(slot => slot.GetSlotNumber() == slotNumber);
        }

        public void AddSlot(ParkingSlot slot)
        {
            parkingSlots.Add(slot);
        }

        public void AnalyzeDailyParking()
        {
            Console.WriteLine("\nDaily Parking Analysis:");
            Console.WriteLine($"Total Parked Vehicles Today: {parkedVehicles.Count}");
            Console.WriteLine($"Currently Parked Vehicles: {parkedVehicles.Count(v => v.GetPlateNumber() != null)}");
            double totalFees = 0;
            foreach (var ticket in parkingTickets)
            {
                totalFees += ticket.CalculateParkingFee();
            }
            Console.WriteLine($"Total Collected Fees: {totalFees:C2}");
        }

        public void DisplayMenu()
        {
            Console.WriteLine("================================================");
            Console.WriteLine("Welcome to Parking Management System");
            Console.WriteLine("================================================");
            Console.WriteLine("1. Park Vehicle");
            Console.WriteLine("2. Remove Vehicle");
            Console.WriteLine("3. View Available Slots");
            Console.WriteLine("4. View Parking History");
            Console.WriteLine("5. Analyze Daily Parking");
            Console.WriteLine("6. Exit");
        }

        public void HandleUserInput()
        {
            bool exit = false;
            while (!exit)
            {
                DisplayMenu();
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        ParkVehicleInput();
                        break;
                    case "2":
                        RemoveVehicleInput();
                        break;
                    case "3":
                        ViewAvailableSlots();
                        break;
                    case "4":
                        ViewParkingHistory();
                        break;
                    case "5":
                        AnalyzeDailyParking();
                        break;
                    case "6":
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Invalid choice, try again.");
                        break;
                }
            }
        }

        private void ParkVehicleInput()
        {
            Console.WriteLine("Choose Vehicle Type:");
            Console.WriteLine("1. Car");
            Console.WriteLine("2. Motorcycle");
            Console.WriteLine("3. Truck");
            string typeChoice = Console.ReadLine();

            Console.WriteLine("Enter Vehicle Plate Number:");
            string plateNumber = Console.ReadLine();

            Vehicle vehicle = null;
            if (typeChoice == "1") vehicle = new Car(plateNumber, 15);
            else if (typeChoice == "2") vehicle = new Motorcycle(plateNumber, 10);
            else if (typeChoice == "3") vehicle = new Truck(plateNumber, 20);

            if (vehicle != null)
            {
                ParkVehicle(vehicle);
            }
            else
            {
                Console.WriteLine("Invalid vehicle type.");
            }
        }

        private void RemoveVehicleInput()
        {
            Console.WriteLine("Enter Vehicle Plate Number:");
            string plateNumber = Console.ReadLine();
            RemoveVehicle(plateNumber);
        }
    }

    public class Program
    {
        public static void Main(string[] args)
        {
            ParkingManager manager = new ParkingManager();

            manager.AddSlot(new RegularSlot(1));
            manager.AddSlot(new VIPSlot(2));
            manager.AddSlot(new ElectricSlot(3));

            manager.HandleUserInput();
        }
    }
}
