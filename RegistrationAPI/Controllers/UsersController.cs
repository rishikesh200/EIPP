using Microsoft.AspNetCore.Mvc;
using RegistrationAPI.Data;
using RegistrationAPI.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace RegistrationAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext _db;

        public UsersController(AppDbContext db)
        {
            _db = db;
        }

        // GET: api/users
        [HttpGet]
        public IActionResult GetAll()
        {
            var users = _db.Users.Select(u => new { u.Id, u.FirstName, u.LastName, u.Email }).ToList();
            return Ok(users);
        }

        // POST: api/users/register
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] User user)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Age validation
            var age = DateTime.Today.Year - user.DateOfBirth.Year;
            if (user.DateOfBirth.Date > DateTime.Today.AddYears(-age)) age--;
            if (age < 18)
                return BadRequest(new { message = "User must be at least 18 years old." });

            // Email uniqueness check
            if (_db.Users.Any(u => u.Email == user.Email))
                return BadRequest(new { message = "Email already registered." });

            // Hash password
            user.Password = BCrypt.Net.BCrypt.HashPassword(user.Password);

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            return Ok(new { user.Id, user.FirstName, user.LastName, user.Email });
        }
    }
}
