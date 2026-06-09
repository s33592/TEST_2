namespace TEST_2.Entities
{
    public class VenueDetail
    {
        public int VenueId { get; set; }

        public Venue Venue { get; set; }
        public string Accessibility { get; set; } = string.Empty;

        public int ParkingSpace { get; set; }

        public string? WebsiteURL { get; set; }
    }
}
