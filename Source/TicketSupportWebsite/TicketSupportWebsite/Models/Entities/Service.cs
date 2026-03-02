using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TicketSupportWebsite.Models.Entities
{
    [Table("Services")]
    public class Service
    {
        [Key]
        public int ServiceID { get; set; }

        [Required]
        public int ServiceTypeID { get; set; }

        [Required]
        [StringLength(100)]
        public string? ServiceName { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }
        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public virtual ServiceType? ServiceType { get; set; } 
        public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
        //public string ServiceTypeName { get; internal set; }
    }
}
