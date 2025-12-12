using System.ComponentModel.DataAnnotations;

namespace Elpis_CRM.Model
{
    public class Deals
    {
        [Key]
        public string Name { get; set; } = string.Empty;
        public string DealValue { get; set; } = string.Empty;
        public string AccountName { get; set; } = string.Empty;
        public string RelatedContacts { get; set; } = string.Empty;
        public string DealStage { get; set; } = string.Empty;
        public string EnquiryNumber { get; set; } = string.Empty;
    }
}
