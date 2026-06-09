namespace TEST_2.DTOs
{
    public class EventDto
    {
        public int EventId { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }
        public decimal TicketPrice { get; set; }

        public string Status { get; set; } = string.Empty;

        public VenueDto Venue { get; set; }

        public List<RegistrationDto> Registrations { get; set; }
    }
}
