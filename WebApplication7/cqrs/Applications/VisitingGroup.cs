using MyMediator.Interfaces;
using MyMediator.Types;
using WebApplication7.DB;

namespace WebApplication7.cqrs.Applications
{
    public class VisitingGroup : IRequest
    {
        public GroupApplicationContactDTO groupApplicationContact { get; set; }

        public class ListStudentByGroupIndexCommandHandler :
            IRequestHandler<VisitingGroup, Unit>
        {

            private readonly PumatiContext db;
            public ListStudentByGroupIndexCommandHandler(PumatiContext db)
            {
                this.db = db;
            }

            public async Task<Unit> HandleAsync(VisitingGroup request,
                CancellationToken ct = default)
            {
                WebApplication7.DB.GroupApplicationContact group = new WebApplication7.DB.GroupApplicationContact { Id = request.groupApplicationContact.Id,
                ApplicationId = request.groupApplicationContact.ApplicationId,
                ContactName = request.groupApplicationContact.ContactName,
                    ContactEmail = request.groupApplicationContact.ContactEmail,
                    ContactPhone = request.groupApplicationContact.ContactPhone,
                    Organization = request.groupApplicationContact.Organization
                };
                db.GroupApplicationContacts.Add(group);
                await db.SaveChangesAsync();
                return Unit.Value;

            
            }
        }
    }
}
