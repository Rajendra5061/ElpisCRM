using Elpis_CRM.Data;
using Elpis_CRM.Model;
using System.Net.Mail;
using System.Net;
using Microsoft.EntityFrameworkCore;


/// <summary>
/// Provides functionality for generating OTPs, validating OTPs,
/// sending OTP emails, and updating user passwords during the password reset process.
/// </summary>
public class ForgotPasswordService
{
    private readonly AppDbContext _loginDb;

    /// <summary>
    /// In-memory store for OTP data mapped by email.
    /// This is used temporarily for validation.
    /// </summary>
    private static readonly Dictionary<string, Otps> otpStore = new();

    /// <summary>
    /// Initializes a new instance of the <see cref="ForgotPasswordService"/> class.
    /// </summary>
    /// <param name="loginDb">The application's database context for authentication.</param>
    public ForgotPasswordService(AppDbContext loginDb)
    {
        _loginDb = loginDb;
    }

    /// <summary>
    /// Generates a new OTP for a given email and sends it via email.
    /// Stores the OTP with a 5-minute expiration.
    /// </summary>
    /// <param name="email">The user's email address.</param>
    /// <returns>A message indicating that the OTP was sent.</returns>
    public string GenerateOtp(string email)
    {
        int otp = new Random().Next(1000, 9999);

        otpStore[email] = new Otps
        {
            Email = email,
            Otp = otp,
            ExpiryTime = DateTime.Now.AddMinutes(5)
        };

        SendEmail(email, otp);
        return "OTP sent successfully";
    }

    /// <summary>
    /// Validates a submitted OTP by checking the in-memory OTP store.
    /// If valid, marks the OTP entry as verified.
    /// </summary>
    /// <param name="otp">The OTP entered by the user.</param>
    /// <returns>A message indicating whether validation succeeded or failed.</returns>
    public string ValidateOtp(int otp)
    {
        foreach (var kvp in otpStore)
        {
            var data = kvp.Value;

            if (data.Otp == otp && data.ExpiryTime > DateTime.Now)
            {
                otpStore[data.Email].ExpiryTime = DateTime.Now.AddMinutes(5); // extend session
                otpStore[data.Email].Otp = -1; // mark as validated
                return "OTP validated successfully";
            }
        }

        return "Invalid or expired OTP";
    }

    /// <summary>
    /// Updates the user's password after the OTP has been validated.
    /// Searches for the OTP entry marked as validated (OTP = -1).
    /// </summary>
    /// <param name="newPassword">The new password to set for the user.</param>
    /// <returns>A message indicating whether the password update succeeded.</returns>
    public async Task<string> UpdatePasswordAsync(string newPassword)
    {
        var validatedEntry = otpStore.Values.FirstOrDefault(o => o.Otp == -1);

        if (validatedEntry == null)
        {
            return "OTP not validated";
        }

        var user = await _loginDb.Login.FirstOrDefaultAsync(u => u.Email == validatedEntry.Email);

        if (user == null)
        {
            return "User not found";
        }

        user.Password = newPassword;
        await _loginDb.SaveChangesAsync();

        otpStore.Remove(validatedEntry.Email);
        return "Password updated successfully";
    }

    /// <summary>
    /// Sends an OTP email using SMTP.
    /// </summary>
    /// <param name="userEmail">The email address to send the OTP to.</param>
    /// <param name="otp">The generated OTP value.</param>
    private void SendEmail(string userEmail, int otp)
    {
        var fromAddress = new MailAddress("venkat.t@elpisitsolutions.com", "Elpis CRM OTP Service");
        var toAddress = new MailAddress(userEmail.Trim());
        const string fromPassword = "Elpisit108@venkat";

        string subject = "Your OTP Code";
        string body = $"Your OTP code is {otp}. It will expire in 5 minutes.";

        using var smtp = new SmtpClient
        {
            Host = "smtp.office365.com",
            Port = 587,
            EnableSsl = true,
            Credentials = new NetworkCredential(fromAddress.Address, fromPassword)
        };

        using var message = new MailMessage(fromAddress, toAddress)
        {
            Subject = subject,
            Body = body
        };

        smtp.Send(message);
    }
}
