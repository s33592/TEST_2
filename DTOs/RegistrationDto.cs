namespace TEST_2.DTOs
{
    public class RegistrationDto
    {
        public DateTime RegisteredAt { get; set; }

        public string SeatNumber { get; set; } 

        public AttendeeDto Attendee { get; set; }
    }
}
