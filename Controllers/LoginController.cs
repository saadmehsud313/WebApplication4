using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication4.Services;
using WebApplication4.Models;
namespace WebApplication4.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly LoginServices _loginService;
        public LoginController(LoginServices loginService)
        {
            _loginService = loginService;
        }
        [HttpGet("{email}/{password}")]
        public async Task<IActionResult> LoginUser(string email,string password)
        {
            var result = await _loginService.LoginCheck(email,password);
            Console.WriteLine($"Email:{email} Password:{password}");
            return result ? Ok("Login Successful For User"+email) : BadRequest("Invalid Credentials.");
        }
        [HttpGet("{email}")]
        public async Task<ActionResult<UserAccount>> GetUserData(string email)
        {
            var result = await _loginService.GetUserData(email);
            return result != null ? Ok(result) : NotFound("User Not Found With This ID ");
        }
    }
}
