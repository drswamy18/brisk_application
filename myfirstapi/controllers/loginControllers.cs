using LoginApi.Data;
using LoginApi.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LoginApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class LoginController : ControllerBase
    {
        private readonly LoginDbContext _context;

        public LoginController(LoginDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<LoginResponse>> GetLogins([FromQuery] string message = "")
        {
            var logins = await _context.login.ToListAsync();

            var response = new LoginResponse
            {
                Success = true,
                Message = string.IsNullOrEmpty(message)
                    ? $"{logins.Count} logins found"
                    : message,
                Logins = logins,
                TotalCount = logins.Count
            };

            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Login>> GetLogins(int id)
        {
            var login = await _context.login.FindAsync(id);
            if (login == null)
            {
                return NotFound();
            }
            return login;
        }

        [HttpPost]
        public async Task<ActionResult<Login>> createLogin(LoginDto loginDto)
        {
            var login = new Login
            {
                Name = loginDto.Name,
                password = loginDto.password
            };

            _context.login.Add(login);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetLogins),
            new
            {
                id = login.Id,
            }, login
            );
        }

    }

}