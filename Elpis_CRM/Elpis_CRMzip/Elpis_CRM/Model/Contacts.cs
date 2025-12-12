using System.ComponentModel.DataAnnotations;

namespace Elpis_CRM.Model
{
    public class Contacts
    {
        [Key]
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Work { get; set; } = string.Empty;
        public string Accounts { get; set; } = string.Empty;
        public string NextActivity { get; set; } = string.Empty;
        public int Score { get; set; }
        public string Tags { get; set; } = string.Empty;
        public string SalesOwner { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;

    }
}


