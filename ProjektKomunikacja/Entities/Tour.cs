namespace ProjektKomunikacja.Entities
{
    public class Tour
    {
        public int Id { get; set; }
        public string TourName { get; set; } = string.Empty;
        public int CountryId { get; set; }
        public int Length { get; set; }
        public string Description { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }

        public Country Country { get; set; } = default!;
        public ICollection<Offer> Offers { get; set; } = new List<Offer>();
    }
}