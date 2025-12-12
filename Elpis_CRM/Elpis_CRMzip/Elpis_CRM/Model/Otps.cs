namespace Elpis_CRM.Model
{
    public class EmailRequest
    {
        public string Email { get; set; } = string.Empty;
    }

    public class OtpValidationRequest
    {
        public int Otp { get; set; }
    }

    public class ResetPasswordRequest
    {
        public string NewPassword { get; set; } = string.Empty;
    }

    public class Otps
    {
        public string Email { get; set; } = string.Empty;
        public int Otp { get; set; }
        public DateTime ExpiryTime { get; set; }
    }
}
