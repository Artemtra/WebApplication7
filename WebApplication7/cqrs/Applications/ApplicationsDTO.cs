using WebApplication7.DB;

namespace WebApplication7.cqrs.Applications
{
    public class ApplicationsDTO
    {
        public int Id { get; set; }

        public string? ApplicationType { get; set; }

        public string? Status { get; set; }

        public string? RejectionReason { get; set; }

        public DateOnly? StartDate { get; set; }

        public DateOnly? EndDate { get; set; }

        public string? Purpose { get; set; }

        public int? DepartmentId { get; set; }

        public int? EmployeeId { get; set; }

        public string? ApplicantEmail { get; set; }

        public DateTime? CreatedAt { get; set; }

        public string? UpdatedAt { get; set; }

    }
}
