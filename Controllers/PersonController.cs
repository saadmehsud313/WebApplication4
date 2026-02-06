using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
using WebApplication4.Services;
using WebApplication4.Models;

namespace WebApplication4.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonController : ControllerBase
    {
        private readonly PersonService _personService;
        public PersonController(PersonService ps) {
            _personService = ps;
        }
        [HttpGet(Name = "GetAllPersons")]
        public async Task<ActionResult<List<Person>>> GetAllPersons()
        {
            var result = _personService.GetAllPersons();
            return Ok(result);
        }
        [HttpGet ("{id}")]
        public async Task<ActionResult<Person>> GetPersonByID(int id)
            {
            var result = _personService.GetPersonByID(id);
            return result!=null ? Ok(result) : NotFound("Person With This Id Does Not Exist");
            }

    }
}
