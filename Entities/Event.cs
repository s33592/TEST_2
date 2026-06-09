namespace TEST_2.Entities
{
    public class Event
    {
        public int EventId { get; set; }

        public int VenueId { get; set; }

        public Venue Venue { get; set; }

        public string Name { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }

        public decimal TicketPrice { get; set; }

        public string Status { get; set; } = string.Empty;

        public ICollection<Registration> Registrations { get; set; }

    }
}
