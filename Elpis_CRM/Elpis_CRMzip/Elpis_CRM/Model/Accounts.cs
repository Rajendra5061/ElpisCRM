
using System.ComponentModel.DataAnnotations;

namespace Elpis_CRM.Model
{
    public class Accounts
    {
        // public int Id { get; set; }
        [Key]
        public string Name { get; set; } = string.Empty;
        public string RelatedContacts { get; set; } = string.Empty;
        public string Website { get; set; } = string.Empty;
        public string OpenDealsAmount { get; set; } = string.Empty;
        public string SalesOwner { get; set; } = string.Empty;
        public string NextActivity { get; set; } = string.Empty;
        public string Enquiry { get; set; } = string.Empty;
    }
}
