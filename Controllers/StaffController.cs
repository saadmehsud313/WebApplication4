using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication4.Services;
using WebApplication4.Models;
namespace WebApplication4.Controllers
{
    [Route("khang/[controller]")]
    [ApiController]
    public class StaffController : ControllerBase

    {
        private readonly StaffService _staffService;
        public StaffController(StaffService staffService)
        {
            _staffService = staffService;
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetStaffByID(int id)
        {
            var staff = await _staffService.GetStaff(id);
            return staff!=null ? Ok(staff) : NotFound("Staff Not Found.");
        }
        
    }
}
