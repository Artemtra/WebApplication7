namespace WebApplication7.cqrs.Applications
{
    public class PersonalVisitorDTO
    {
        public int Id { get; set; }

        public int? ApplicationId { get; set; }

        public string? LastName { get; set; }

        public string? FirstName { get; set; }

        public string? Phone { get; set; }

        public string? Email { get; set; }

        public byte[] Organization { get; set; } = null!;

        public DateOnly? BirthDate { get; set; }

        public string? PassportSeries { get; set; }

        public string? PassportNumber { get; set; }
    }
}