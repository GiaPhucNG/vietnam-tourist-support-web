using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TicketSupportWebsite.Models.Entities
{
    [Table("TicketPriority")]
    public class TicketPriority
    {
        [Key]
        public int PriorityID { get; set; }

        [Required]
        [StringLength(50)]
        public string? PriorityName { get; set; }       

        [StringLength(500)]
        public string? Description { get; set; }
        [Required]
        public int? SLAHours { get; set; }
        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
    }
}
