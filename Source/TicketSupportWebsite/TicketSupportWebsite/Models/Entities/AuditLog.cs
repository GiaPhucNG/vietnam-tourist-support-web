using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TicketSupportWebsite.Models.Entities
{
    [Table("AuditLog")]
    public class AuditLog
    {
        [Key]
        public int AuditID { get; set; }

        [Required]
        public int TicketID { get; set; }

        [Required]
        [StringLength(100)]
        public string? Action { get; set; }            // Update Status, Assign Agent...

        [Column(TypeName = "NVARCHAR(MAX)")]
        public string? OldValue { get; set; }

        [Column(TypeName = "NVARCHAR(MAX)")]
        public string? NewValue { get; set; }

        public DateTime ChangedAt { get; set; } = DateTime.Now;

        [Required]
        public int ChangedBy { get; set; }

        public virtual Ticket Ticket { get; set; } = null!;
        //public virtual User Changer { get; set; } = null!;
    }
}
