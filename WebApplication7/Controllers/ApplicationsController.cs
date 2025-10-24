using Microsoft.AspNetCore.Mvc;
using MyMediator.Types;
using System.Security.Cryptography;
using WebApplication7.cqrs.Applications;
using WebApplication7.DB;

namespace WebApplication7.Controllers
{
    [ApiController]
    [Route("Applications")]
    public class ApplicationsController : ControllerBase
    {
        private readonly Mediator mediator;
        public ApplicationsController(Mediator mediator)
        {
            this.mediator = mediator;
        }

        [HttpPost("Personal")]
        public async Task<ActionResult> PersonalVisit(DepartmentDTO department)
        {
            if (department == null)
            {
                return BadRequest();
            }
            if (string.IsNullOrEmpty(department.Name))
            {
                return BadRequest("необходимо ввести имя");
            }
            if (department.Code == null)
            {
                return BadRequest("необходимо ввести пароль");
            }
            try
            {
                var command = new VisitingPersonal { Department = department };
                await mediator.SendAsync(command);


                return Ok(); 
            }
            catch
            {
                return StatusCode(501);
            }
        }

        [HttpPost("Group")]
        public async Task<ActionResult> VisiringGroup(GroupApplicationContactDTO groupApplicationContact)
        {
            if (groupApplicationContact == null)
            {
                return BadRequest();
            }
            if (string.IsNullOrEmpty(groupApplicationContact.ContactName))
            {
                return BadRequest("необходимо ввести имя");
            }
            if (string.IsNullOrEmpty(groupApplicationContact.ContactEmail))
            {
                return BadRequest("необходимо ввести имя");
            }
            if (string.IsNullOrEmpty(groupApplicationContact.ContactPhone))
            {
                return BadRequest("необходимо ввести имя");
            }
            if (string.IsNullOrEmpty(groupApplicationContact.Organization))
            {
                return BadRequest("необходимо ввести имя");
            }
            if (groupApplicationContact.ApplicationId == null)
            {
                return BadRequest("необходимо ввести id");
            }
            try
            {
                var command = new VisitingGroup { groupApplicationContact = groupApplicationContact };
                await mediator.SendAsync(command);


                return Ok();
            }
            catch
            {
                return StatusCode(501);
            }
        }
        [HttpGet("{id}")]
        public async Task<ActionResult> VisitingPersonalEmail()
        {
            var command = new VisitingID {};
            var result = await mediator.SendAsync(command);
            return Ok(result);
        }
    }
}
