namespace ProjektKomunikacja.Entities
{
    public class Country
    {
        public int Id { get; set; }
        public string CountryName { get; set; } = string.Empty;
        public ICollection<Tour> Tours { get; set; } = new List<Tour>();

    }
}
