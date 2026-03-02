using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TicketSupportWebsite.Models.Entities
{
    [Table("Comments")]
    public class Comment
    {
        [Key]
        public int CommentID { get; set; }

        [Required]
        public int TicketID { get; set; }

        [Required]
        [Column(TypeName = "NVARCHAR(MAX)")]
        public string CommentText { get; set; } = string.Empty;   

        [Required]
        public DateTime CommentedAt { get; set; } = DateTime.Now;

        [Required]
        public string CommentedBy { get; set; } = null!;

        public virtual Ticket? Ticket { get; set; }

        [ForeignKey("CommentedBy")]
        public virtual ApplicationUser Commenter { get; set; } = null!;
    }
}
