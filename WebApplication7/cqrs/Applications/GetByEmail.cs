using MyMediator.Interfaces;
using WebApplication7.DB;

namespace WebApplication7.cqrs.Applications
{
    public class GetByEmail : IRequest <he GroupApplicationContactDTO>
    {
        public string Email { get; set; }

        public class ListStudentByGroupIndexCommandHandler :
            IRequestHandler<GetByEmail, List<GroupApplicationContactDTO>>
        {
            private readonly PumatiContext db;

            public ListStudentByGroupIndexCommandHandler(PumatiContext db)
            {
                this.db = db;
            }

            public async Task<List<GroupApplicationContactDTO>> Handle(
                GetByEmail request,
                CancellationToken ct = default)
            {
                // Получаем персональные заявки по email
                var applications = await db.Applications
                    .Where(a => a.ApplicantEmail == request.Email &&
                               a.ApplicationType == "Personal")
                    .Select(a => new GroupApplicationContactDTO
                    {
                        Id = a.Id,
                        ApplicationType = a.ApplicationType,
                        DepartmentName = a.Department.Name,
                        VisitDate = a.VisitDate,
                        Status = a.Status,
                        RejectionReason = a.RejectionReason
                    })
                    .ToListAsync(ct);

                return applications;
            }
        }
    }
}
