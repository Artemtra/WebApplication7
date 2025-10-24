namespace WebApplication7.cqrs.Applications
{
    public class GroupApplicationContactDTO
    {
        public int Id { get; set; }

        public int? ApplicationId { get; set; }

        public string? ContactName { get; set; }

        public string? ContactEmail { get; set; }

        public string ContactPhone { get; set; } = null!;

        public string Organization { get; set; } = null!;
    }
}