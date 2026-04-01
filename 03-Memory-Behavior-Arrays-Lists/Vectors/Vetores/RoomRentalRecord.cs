namespace Vetores
{
    public class RoomRentalRecord
    {
        public string GuestName { get; set; }
        public string GuestEmail { get; set; }

        public RoomRentalRecord(string guestName, string guestEmail)
        {
            GuestName = guestName;
            GuestEmail = guestEmail;
        }
    }
}
