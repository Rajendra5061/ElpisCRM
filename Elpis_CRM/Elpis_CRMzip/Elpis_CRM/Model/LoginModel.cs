using System.ComponentModel.DataAnnotations;

namespace Elpis_CRM.Model
{
    public class LoginModel
    {
        [Key]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        [Required]
        [StringLength(50)]
        public string Password { get; set; } = string.Empty;
        public string Outlook {  get; set; } = string.Empty;
    }
}
