using MyMediator.Interfaces;
using MyMediator.Types;
using WebApplication7.DB;

namespace WebApplication7.cqrs.Applications
{
    public class VisitingID : IRequest<IEnumerable< ApplicationsDTO>>
    {
        public ApplicationsDTO ID { get; set; }

        public class ListStudentByGroupIndexCommandHandler :
            IRequestHandler<VisitingID, ApplicationsDTO>
        {

            private readonly PumatiContext db;
            public ListStudentByGroupIndexCommandHandler(PumatiContext db)
            {
                this.db = db;
            }

            public async Task<Unit> HandleAsync(VisitingID request,
                CancellationToken ct = default)
            {
                WebApplication7.DB.Department group = new WebApplication7.DB.Department { Id = request.PersonalEmeil.Id,};
                db.Departments.Add(group);
                await db.SaveChangesAsync();
                return Unit.Value;
            }
        }
    }
}