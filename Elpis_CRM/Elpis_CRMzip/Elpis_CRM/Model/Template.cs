using System.ComponentModel.DataAnnotations;

namespace Elpis_CRM.Model
{
    public class Template
    {
        [Key]
        public string Name { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
    }
}


