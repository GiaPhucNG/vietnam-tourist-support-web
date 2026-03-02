using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TicketSupportWebsite.Models.Entities
{
    [Table("ServiceType")]
    public class ServiceType
    {
        [Key]
        public int ServiceTypeID { get; set; }

        [Required]
        [StringLength(100)]
        public string? ServiceTypeName { get; set; } 

        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public virtual ICollection<Service> Services { get; set; } = new List<Service>();
    }
}
