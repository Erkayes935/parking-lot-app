// Importing necessary namespaces for basic functionality, collections, and LINQ operations
using System;
using System.Collections.Generic;
using System.Linq;

// ParkingLot class manages the parking lot logic and data
class ParkingLot
{
    // Total number of parking slots
    private int totalLots;
    // Dictionary to map slot numbers to vehicles (null if slot is empty)
    private Dictionary<int, Vehicle?> slots = new Dictionary<int, Vehicle?>();

    // Constructor initializes the parking lot with the given number of slots
    public ParkingLot(int totalLots)
    {
        this.totalLots = totalLots;
        // Initialize all slots as empty (null)
        for (int i = 1; i <= totalLots; i++)
        {
            slots[i] = null; // Slot kosong
        }
    }

    // Parks a vehicle in the first available slot
    public void ParkVehicle(string registrationNumber, string color, string type)
    {
        // Only allow 'Mobil' (car) and 'Motor' (motorcycle)
        if (type != "Mobil" && type != "Motor")
        {
            Console.WriteLine("Hanya Mobil dan Motor yang diperbolehkan.");
            return;
        }

        // Find the first available slot (where value is null)
        var availableSlot = slots.FirstOrDefault(s => s.Value == null).Key;
        if (availableSlot == 0) 
        {
            Console.WriteLine("Maaf, parkiran penuh.");
            return;
        }

        // Park the vehicle in the available slot
        slots[availableSlot] = new Vehicle(registrationNumber, color, type);
        Console.WriteLine($"Allocated slot number: {availableSlot}");
    }

    // Removes a vehicle from a slot (makes it empty)
    public void Leave(int slotNumber)
    {
        // Check if slot exists and is not already empty
        if (!slots.ContainsKey(slotNumber) || slots[slotNumber] == null)
        {
            Console.WriteLine("Slot tidak valid atau sudah kosong.");
            return;
        }

        // Set the slot to empty
        slots[slotNumber] = null;
        Console.WriteLine($"Slot number {slotNumber} is free");
    }

    // Prints the status of all slots (occupied slots only)
    public void GetStatus()
    {
        Console.WriteLine("Slot No.\tType\tRegistration No\tColour");
        foreach (var slot in slots)
        {
            if (slot.Value != null)
            {
                Console.WriteLine($"{slot.Key}\t\t{slot.Value.Type}\t{slot.Value.RegistrationNumber}\t{slot.Value.Color}");
            }
            // else
            // {
            //     Console.WriteLine($"{slot.Key}\tKosong");
            // }
        }

    }

    // Counts and prints the number of vehicles by type
    public void GetVehicleCountByType(string type)
    {
        int count = slots.Values.Count(v => v != null && v.Type == type); // Count vehicles of the specified type
        Console.WriteLine($"{type}: {count}"); // Print the count of vehicles of the specified type
        if (count == 0)
        {
            Console.WriteLine($"Tidak ada kendaraan jenis {type} di parkiran.");
        }
    }
    
    // Prints registration numbers for vehicles with odd or even plate numbers
    public void GetRegistrationNumbersByPlateType(bool isOdd)
    {
        var result = slots.Values // Filter vehicles based on odd/even plate number
            .Where(v => v != null && IsOddPlate(v.RegistrationNumber) == isOdd) // Use IsOddPlate method to determine plate type
            .Select(v => v?.RegistrationNumber) // Select registration numbers
            .ToList(); // Convert to list
        // Print the result
        Console.WriteLine(result.Count > 0 ? string.Join(", ", result) : "Tidak ada kendaraan dengan jenis plat ini.");
    }

    // Helper method to check if a registration number has an odd plate number
    private bool IsOddPlate(string registrationNumber)
    {
    // Assume registration number format: [prefix]-[number]-[suffix], e.g., B-1234-XYZ
        string[] parts = registrationNumber.Split('-');
        if (parts.Length < 2 || !int.TryParse(parts[1], out int plateNumber))
        {
        // If the format is incorrect, treat as not odd
            return false;
        }
        return plateNumber % 2 == 1; // Return true if the plate number is odd
    }

    // Prints registration numbers for vehicles with a specific color
    public void GetRegistrationNumbersByColor(string color)
    {
        var result = slots.Values
            .Where(v => v != null && v.Color.Equals(color, StringComparison.OrdinalIgnoreCase)) // Use case-insensitive comparison for color
            .Select(v => v!.RegistrationNumber) // Select registration numbers
            .ToList(); // Convert to list
        // Print the result
        Console.WriteLine(result.Count > 0 ? string.Join(", ", result) : "Tidak ada kendaraan dengan warna ini.");
    }

    // Prints slot numbers for vehicles with a specific color
    public void GetSlotNumbersByColor(string color)
    {
        var result = slots // Filter slots by color
            .Where(s => s.Value != null && s.Value.Color.Equals(color, StringComparison.OrdinalIgnoreCase)) // Use case-insensitive comparison
            .Select(s => s.Key) // Select slot numbers
            .ToList(); // Convert to list
        // Print the result
        Console.WriteLine(result.Count > 0 ? string.Join(", ", result) : "Tidak ada slot dengan kendaraan warna ini.");
    }

    // Prints the slot number for a given registration number
    public void GetSlotNumberForRegistration(string registrationNumber)
    {
        var slot = slots.FirstOrDefault(s => s.Value != null && s.Value.RegistrationNumber == registrationNumber).Key; // Find the slot number for the given registration number
        // Print the slot number or "Not found" if not found
        Console.WriteLine(slot > 0 ? slot.ToString() : "Not found");
    }
}
// Vehicle class represents a vehicle with registration number, color, and type
class Vehicle
{
    // Properties for registration number, color, and type
    public string RegistrationNumber { get; }
    public string Color { get; }
    public string Type { get; }

    // Constructor to initialize a vehicle
    public Vehicle(string registrationNumber, string color, string type)
    {
        RegistrationNumber = registrationNumber; // Set the registration number of the vehicle
        Color = color; // Set the color of the vehicle
        Type = type; // Set the type of the vehicle (e.g., "Mobil" or "Motor")
    }

}

// Main program class
class Program
{
    static void Main()
    {
        // ParkingLot object, initially null (not created yet)
        ParkingLot? parkingLot = null; // Belum ada objek parkiran

        // Main loop to process user commands
        while (true)
        {
            Console.Write("$ ");
            string? input = Console.ReadLine();
            if (string.IsNullOrEmpty(input))
            {
                Console.WriteLine("Input tidak valid, silakan masukkan perintah.");
                continue;
            }
            // Split input into command and arguments
            string[] parts = input.Split(' ');

            // Switch statement to handle each command
            switch (parts[0])
            {
                // Create a new parking lot with the specified number of slots
                case "create_parking_lot":
                    if (parts.Length < 2 || !int.TryParse(parts[1], out int totalLots))
                    {
                        Console.WriteLine("Format salah. Gunakan: create_parking_lot [jumlah]");
                        continue;
                    }
                    parkingLot = new ParkingLot(totalLots);
                    Console.WriteLine($"Created a parking lot with {totalLots} slots");
                    break;

                // Park a vehicle in the parking lot
                case "park":
                    if (parkingLot == null)
                    {
                        Console.WriteLine("Parkiran belum dibuat. Gunakan: create_parking_lot [jumlah]");
                        continue;
                    }
                    if (parts.Length < 4)
                    {
                        Console.WriteLine("Format salah. Gunakan: park [nomor polisi] [warna] [jenis kendaraan]");
                        continue;
                    }
                    parkingLot.ParkVehicle(parts[1], parts[2], parts[3]);
                    break;

                // Remove a vehicle from a slot
                case "leave":
                    if (parkingLot == null)
                    {
                        Console.WriteLine("Parkiran belum dibuat.");
                        continue;
                    }
                    if (parts.Length < 2 || !int.TryParse(parts[1], out int slotNumber))
                    {
                        Console.WriteLine("Format salah. Gunakan: leave [slot]");
                        continue;
                    }
                    parkingLot.Leave(slotNumber);
                    break;

                // Show the status of the parking lot
                case "status":
                    if (parkingLot == null)
                    {
                        Console.WriteLine("Parkiran belum dibuat.");
                        continue;
                    }
                    parkingLot.GetStatus();
                    break;

                // Show the count of vehicles by type
                case "type_of_vehicles":
                    if (parkingLot == null)
                    {
                        Console.WriteLine("Parkiran belum dibuat.");
                        continue;
                    }
                    if (parts.Length < 2)
                    {
                        Console.WriteLine("Format salah. Gunakan: type_of_vehicles [Mobil/Motor]");
                        continue;
                    }
                    parkingLot.GetVehicleCountByType(parts[1]);
                    break;

                // Show registration numbers for vehicles with odd plate numbers
                case "registration_numbers_for_vehicles_with_odd_plate":
                    if (parkingLot == null)
                    {
                        Console.WriteLine("Parkiran belum dibuat.");
                        continue;
                    }
                    parkingLot.GetRegistrationNumbersByPlateType(true);
                    break;

                // Show registration numbers for vehicles with even plate numbers
                case "registration_numbers_for_vehicles_with_even_plate":
                    if (parkingLot == null)
                    {
                        Console.WriteLine("Parkiran belum dibuat.");
                        continue;
                    }
                    parkingLot.GetRegistrationNumbersByPlateType(false);
                    break;

                // Show registration numbers for vehicles with a specific color
                case "registration_numbers_for_vehicles_with_colour":
                    if (parkingLot == null)
                    {
                        Console.WriteLine("Parkiran belum dibuat.");
                        continue;
                    }
                    if (parts.Length < 2)
                    {
                        Console.WriteLine("Format salah. Gunakan: registration_numbers_for_vehicles_with_colour [warna]");
                        continue;
                    }
                    parkingLot.GetRegistrationNumbersByColor(parts[1]);
                    break;

                // Show slot numbers for vehicles with a specific color
                case "slot_numbers_for_vehicles_with_colour":
                    if (parkingLot == null)
                    {
                        Console.WriteLine("Parkiran belum dibuat.");
                        continue;
                    }
                    if (parts.Length < 2)
                    {
                        Console.WriteLine("Format salah. Gunakan: slot_numbers_for_vehicles_with_colour [warna]");
                        continue;
                    }
                    parkingLot.GetSlotNumbersByColor(parts[1]);
                    break;

                // Show slot number for a given registration number
                case "slot_number_for_registration_number":
                    if (parkingLot == null)
                    {
                        Console.WriteLine("Parkiran belum dibuat.");
                        continue;
                    }
                    if (parts.Length < 2)
                    {
                        Console.WriteLine("Format salah. Gunakan: slot_number_for_registration_number [nomor polisi]");
                        continue;
                    }
                    parkingLot.GetSlotNumberForRegistration(parts[1]);
                    break;

                // Exit the program
                case "exit":
                    return;

                // Handle unknown commands
                default:
                    Console.WriteLine("Perintah tidak dikenali.");
                    break;
            }
        }
    }
}