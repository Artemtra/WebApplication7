using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using MyMediator.Interfaces;
using MyMediator.Types;
using System.Security.Cryptography;
using WebApplication7.DB;

namespace WebApplication7.cqrs.Applications
{
    public class VisitingPersonal : IRequest
    {
        public DepartmentDTO Department { get; set; }

        public class ListStudentByGroupIndexCommandHandler :
            IRequestHandler<VisitingPersonal, Unit>
        {

            private readonly PumatiContext db;
            public ListStudentByGroupIndexCommandHandler(PumatiContext db)
            {
                this.db = db;
            }

            public async Task<Unit> HandleAsync(VisitingPersonal request,
                CancellationToken ct = default)
            {
                WebApplication7.DB.Department group = new WebApplication7.DB.Department { Id = request.Department.Id, Name = request.Department.Name, Code = request.Department.Code };
                db.Departments.Add(group);
                await db.SaveChangesAsync();
                return Unit.Value;
            }
        }
    }
}
