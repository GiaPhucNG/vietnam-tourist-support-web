using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TicketSupportWebsite.Models.Entities
{
    [Table("Attachments")]
    public class Attachment
    {
        [Key]
        public int AttachmentID { get; set; }

        [Required]
        public int TicketID { get; set; }

        [Required]
        [StringLength(255)]
        public string FileName { get; set; } = null!;

        [Required]
        [StringLength(500)]
        public string FilePath { get; set; } = null!;          // đường dẫn server hoặc URL cloud

        public DateTime UploadedAt { get; set; } = DateTime.Now;

        public string? UploadedBy { get; set; }

        public virtual Ticket Ticket { get; set; } = null!;
    }
}
