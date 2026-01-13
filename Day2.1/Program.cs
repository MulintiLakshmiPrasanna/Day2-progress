// See https://aka.ms/new-console-template for more information
class Program
{
    static void Main(string[] args)
    {
        
        int[] parkingSlots = new int[5]; 
        int choice;

        
        do
        {
            Console.WriteLine("\n--- Smart Parking System ---");
            Console.WriteLine("1. Park Vehicle");
            Console.WriteLine("2. View Parking Status");
            Console.WriteLine("3. Exit");
            Console.Write("Enter your choice: ");

            choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    
                    Console.WriteLine("Select Vehicle Type:");
                    Console.WriteLine("1. Car");
                    Console.WriteLine("2. Bike");
                    Console.WriteLine("3. Truck");
                    Console.WriteLine("4. Others");

                    int vehicleType = int.Parse(Console.ReadLine());

                    switch (vehicleType)
                    {
                        case 1:
                            Console.WriteLine("Car selected.");
                            break;
                        case 2:
                            Console.WriteLine("Bike selected.");
                            break;
                        case 3:
                            Console.WriteLine("Truck selected.");
                            break;
                        default:
                            Console.WriteLine("Other vehicle selected.");
                            break;
                    }

                    
                    bool parked = false;
                    for (int i = 0; i < parkingSlots.Length; i++)
                    {
                        if (parkingSlots[i] == 0)
                        {
                            parkingSlots[i] = 1;
                            Console.WriteLine($"Vehicle parked in slot {i + 1}");
                            parked = true;
                            break;
                        }
                    }

                    if (!parked)
                    {
                        Console.WriteLine("Sorry, parking is full.");
                    }
                    break;

                case 2:
                   
                    Console.WriteLine("\nParking Status:");
                    int slotNumber = 1;
                    foreach (int slot in parkingSlots)
                    {
                        if (slot == 0)
                            Console.WriteLine($"Slot {slotNumber}: Empty");
                        else
                            Console.WriteLine($"Slot {slotNumber}: Occupied");

                        slotNumber++;
                    }
                    break;

                case 3:
                    Console.WriteLine("Exiting system. Thank you!");
                    break;

                default:
                    Console.WriteLine("Invalid choice. Try again.");
                    break;
            }

        } while (choice != 3); 
    }
}

