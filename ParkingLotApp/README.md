# ParkingLotApp

This project is a simple console-based Parking Lot Management System written in C# for .NET. It allows users to create a parking lot, park vehicles, remove vehicles, and query the parking lot status and vehicle information using various commands.

## Features
- Create a parking lot with a specified number of slots
- Park vehicles (only cars and motorcycles are allowed)
- Remove vehicles from slots
- View the status of the parking lot
- Query vehicles by type, color, registration number, and plate number (odd/even)

## Usage
1. Build and run the application using .NET CLI or Visual Studio.
2. Use the following commands in the console:
   - `create_parking_lot [jumlah]` — Create a parking lot with the specified number of slots
   - `park [nomor polisi] [warna] [jenis kendaraan]` — Park a vehicle
   - `leave [slot]` — Remove a vehicle from a slot
   - `status` — Show the status of the parking lot
   - `type_of_vehicles [Mobil/Motor]` — Show the count of vehicles by type
   - `registration_numbers_for_vehicles_with_odd_plate` — Show registration numbers with odd plate numbers
   - `registration_numbers_for_vehicles_with_even_plate` — Show registration numbers with even plate numbers
   - `registration_numbers_for_vehicles_with_colour [warna]` — Show registration numbers by color
   - `slot_numbers_for_vehicles_with_colour [warna]` — Show slot numbers by color
   - `slot_number_for_registration_number [nomor polisi]` — Show slot number for a registration number
   - `exit` — Exit the program

## Example
```
$ create_parking_lot 6
Created a parking lot with 6 slots
$ park B-1234-XYZ Merah Mobil
Allocated slot number: 1
$ status
Slot No.   Type    Registration No Colour
1          Mobil   B-1234-XYZ      Merah
```

## Notes
- Only vehicles of type "Mobil" (car) and "Motor" (motorcycle) are allowed.
- Registration number format is assumed to be `[prefix]-[number]-[suffix]`, e.g., `B-1234-XYZ`.

---

**This is the answer for the test at NTT Indonesia Technology for the .NET Developer role.**
