namespace TEST_2.Entities
{
    public class Venue
    {
        public int VenueId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public int Capacity { get; set; }

        public string Phone { get; set; } = string.Empty;
        public VenueDetail VenueDetail { get; set; }

        public ICollection<Event> Events { get; set; }
    }
}
