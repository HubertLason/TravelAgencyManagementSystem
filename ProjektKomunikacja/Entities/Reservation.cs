namespace ProjektKomunikacja.Entities
{
    public class Reservation
    {
        public int Id { get; set; }


        public int OfferId { get; set; }
        public Offer Offer { get; set; } = default!;
        public int ClientId { get; set; }
        public Client Client { get; set; } = default!;

        public DateTime ReservationDate { get; set; } = DateTime.Now;
        public int ReservedPlaces { get; set; }
        public decimal TotalPrice { get; set; }
    }
}