using Elpis_CRM.Data;
using Elpis_CRM.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Elpis_CRM.Controllers
{
    /// <summary>
    /// Controller responsible for handling user login and account creation operations.
    /// Provides APIs to authenticate users and register new accounts.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class LoginController : ControllerBase
    {
        private readonly AppDbContext _loginDb;

        /// <summary>
        /// Initializes a new instance of the <see cref="LoginController"/> class.
        /// </summary>
        /// <param name="loginDb">The application's database context.</param>
        public LoginController(AppDbContext loginDb)
        {
            _loginDb = loginDb;
        }

        /// <summary>
        /// Verifies user login credentials based on email/phone and password.
        /// </summary>
        /// <param name="login">The login details containing email/phone and password.</param>
        /// <returns>
        /// Returns a success message with user details if authentication is valid,
        /// otherwise returns an appropriate error response.
        /// </returns>
        [HttpPost("check")]
        public async Task<IActionResult> LoginCheck([FromBody] LoginCheck login)
        {
            if (login == null)
            {
                return BadRequest("Invalid request body.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest("Invalid input data.");
            }

            var user = await _loginDb.Login
                .FirstOrDefaultAsync(u =>
                    u.Email == login.EmailOrPhone ||
                    u.Phone == login.EmailOrPhone);

            if (user == null)
            {
                return NotFound("User not found. Please sign up first.");
            }

            if (user.Password != login.Password)
            {
                return BadRequest("Incorrect password.");
            }

            HttpContext.Session.SetString("Email", user.Email);

            return Ok(new
            {
                Message = "Login successful!",
                User = new
                {
                    user.Email,
                    user.Phone
                }
            });
        }

        /// <summary>
        /// Creates a new user account.
        /// </summary>
        /// <param name="login">The login model containing email, phone, and password.</param>
        /// <returns>
        /// Returns a success message if account creation is successful,
        /// or an error if the email is already registered or input is invalid.
        /// </returns>
        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] LoginModel login)
        {
            if (login == null)
            {
                return BadRequest("Invalid request body.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest("Invalid input data.");
            }

            bool exists = await _loginDb.Login.AnyAsync(u => u.Email == login.Email);

            if (exists)
            {
                return Conflict("Email is already registered.");
            }

            _loginDb.Login.Add(login);
            await _loginDb.SaveChangesAsync();

            return Ok("Account created successfully.");
        }
    }
}
