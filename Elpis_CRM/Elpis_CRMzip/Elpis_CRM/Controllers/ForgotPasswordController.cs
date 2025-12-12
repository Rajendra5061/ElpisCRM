using Elpis_CRM.Model;
using Elpis_CRM.Services;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Elpis_CRM.Controllers
{
    /// <summary>
    /// Controller responsible for handling Forgot Password operations such as generating OTP,
    /// validating OTP, and updating the user's password.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class ForgotPasswordController : ControllerBase
    {
        private readonly ForgotPasswordService _forgotPasswordService;

        /// <summary>
        /// Initializes a new instance of the <see cref="ForgotPasswordController"/> class.
        /// </summary>
        /// <param name="forgotPasswordService">Service that manages OTP and password reset logic.</param>
        public ForgotPasswordController(ForgotPasswordService forgotPasswordService)
        {
            _forgotPasswordService = forgotPasswordService;
        }

        /// <summary>
        /// Generates a One-Time Password (OTP) for a given email and sends it via email.
        /// </summary>
        /// <param name="request">Contains the email address to which the OTP should be sent.</param>
        /// <returns>
        /// Returns a success message if OTP is generated, otherwise a validation message.
        /// </returns>
        [HttpPost("generate-otp")]
        public IActionResult GenerateOtp([FromBody] EmailRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Email))
            {
                return BadRequest(new { Message = "Email is required" });
            }

            var result = _forgotPasswordService.GenerateOtp(request.Email);
            return Ok(new { Message = result });
        }

        /// <summary>
        /// Validates the OTP submitted by the user.
        /// </summary>
        /// <param name="request">Contains the OTP entered by the user.</param>
        /// <returns>
        /// Returns success if the OTP is valid and not expired; otherwise returns an error message.
        /// </returns>
        [HttpPost("validate-otp")]
        public IActionResult ValidateOtp([FromBody] OtpRequest request)
        {
            var result = _forgotPasswordService.ValidateOtp(request.Otp);

            if (result == "OTP validated successfully")
            {
                return Ok(new { Message = result });
            }

            return BadRequest(new { Message = result });
        }

        /// <summary>
        /// Updates the user's password after successful OTP validation.
        /// </summary>
        /// <param name="request">Contains the new password.</param>
        /// <returns>
        /// Returns success if the password is updated; otherwise returns an error message.
        /// </returns>
        [HttpPost("update-password")]
        public async Task<IActionResult> UpdatePassword([FromBody] ResetPasswordRequest request)
        {
            var result = await _forgotPasswordService.UpdatePasswordAsync(request.NewPassword);

            if (result == "Password updated successfully")
            {
                return Ok(new { Message = result });
            }

            return BadRequest(new { Message = result });
        }
    }
}
