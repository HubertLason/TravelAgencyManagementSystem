namespace ProjektKomunikacja.Entities
{
    public class Offer
    {
        public int Id { get; set; }
        public int TourId { get; set; }
        public int Places { get; set; }
        public decimal Price { get; set; }
        public DateTime Date { get; set; }
        public Tour Tour { get; set; } = default!;
    }
}
