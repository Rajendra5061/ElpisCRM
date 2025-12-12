using System.ComponentModel.DataAnnotations;

namespace Elpis_CRM.Model
{
    public class TaskList
    {
        [Key]
        public string Title { get; set; }
        public string Description { get; set; }
        public string TaskType { get; set; }
        [Required]
        public DateTime DueDate { get; set; }
        public string OutCome { get; set; }
        public string Owner { get; set; }
        public string RelatedTo { get; set; }
        public string Collaborators { get; set; }
    }
}
