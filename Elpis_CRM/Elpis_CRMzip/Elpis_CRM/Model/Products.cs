using System.ComponentModel.DataAnnotations;

namespace Elpis_CRM.Model
{
    public class Products
    {
        [Key]
        public string Name { get; set; } = string.Empty;
        public string Active { get; set; } = string.Empty;
        public string BaseCurrencyAmount { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string CreatedAt { get; set; } = string.Empty;
        public string CreatedBy { get; set; } = string.Empty;
    }
}
