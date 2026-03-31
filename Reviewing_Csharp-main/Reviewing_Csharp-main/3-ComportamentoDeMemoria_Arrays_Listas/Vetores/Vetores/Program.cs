using System;

namespace Vetores
{
    internal class Program
    {
        static void Main(string[] args)
        {
            RoomRentalRecord[] roomBookings = new RoomRentalRecord[10];
            
            Console.WriteLine("How many rooms will be rented?");
            int rentedRoomsCount = Convert.ToInt32(Console.ReadLine());

            for (int i = 0; i < rentedRoomsCount; i++)
            {
                Console.Write($"Booking #{i + 1} guest name: ");
                string guestName = Console.ReadLine() ?? string.Empty;

                Console.Write($"Booking #{i + 1} guest email: ");
                string guestEmail = Console.ReadLine() ?? string.Empty;

                Console.Write($"Booking #{i + 1} room number (0-9): ");
                int selectedRoom = Convert.ToInt32(Console.ReadLine());

                if (selectedRoom < 0 || selectedRoom >= roomBookings.Length)
                {
                    Console.WriteLine("Invalid room number. Please choose a value between 0 and 9.");
                    i--;
                    continue;
                }

                if (roomBookings[selectedRoom] != null)
                {
                    Console.WriteLine("This room is already occupied. Choose another room.");
                    i--;
                    continue;
                }

                roomBookings[selectedRoom] = new RoomRentalRecord(guestName, guestEmail);
            }
            
            Console.WriteLine("Occupied rooms:");
            for (int i = 0; i < roomBookings.Length; i++)
            {
                if (roomBookings[i] != null)
                {
                    Console.WriteLine(i + ": " + roomBookings[i].GuestName + ", " + roomBookings[i].GuestEmail);
                }
            }
        }
    }
}
