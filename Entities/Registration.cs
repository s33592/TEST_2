namespace TEST_2.Entities
{
    public class Registration
    {
        public int AttendeeId { get; set; }
        
        public Attendee Attendee { get; set; }

        public int EventId { get; set; }
        
        public Event Event { get; set; }

        public DateTime RegisteredAt { get; set; }

        public string? SeatNumber { get; set; }
    }
}
