namespace TEST_2.Entities
{
    public class Attendee
    {
        public int AtendeeId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;

        public ICollection<Registration> Registrations { get; set; }

    }
}
