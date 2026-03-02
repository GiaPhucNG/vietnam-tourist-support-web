using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TicketSupportWebsite.Models.Entities
{
    [Table("TicketStatus")]
    public class TicketStatus
    {
        [Key]
        public int StatusID { get; set; }

        [Required]
        [StringLength(50)]
        public string StatusName { get; set; } = null!;        

        [StringLength(100)]
        public string? Description { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
    }
}
