using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace TicketSupportWebsite.Models.Entities
{
    [Table("Tickets")]
    public class Ticket
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int TicketID { get; set; }

        [Required]
        [StringLength(20)]
        public string TicketCode { get; set; } = string.Empty;

        // THÔNG TIN KHÁCH HÀNG
        [Required(ErrorMessage = "Please enter your full name")]
        [StringLength(100)]
        public string CustomerName { get; set; } = null!;

        [Required(ErrorMessage = "Please enter your email")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        [StringLength(255)]
        public string CustomerEmail { get; set; } = null!;

        [Phone(ErrorMessage = "Invalid phone number")]
        [StringLength(20)]
        public string? CustomerPhone { get; set; }

        [Required(ErrorMessage = "Please enter subject")]
        [StringLength(255)]
        public string Subject { get; set; } = null!;

        [Required(ErrorMessage = "Please describe your issue")]
        [Column(TypeName = "NVARCHAR(MAX)")]
        public string Description { get; set; } = null!;

        // KHÓA NGOẠI
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a category")]  
        public int CategoryID { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Please select a priority")]  
        public int PriorityID { get; set; }

        [Required] public int StatusID { get; set; } = 1;
        public int? ServiceID { get; set; }

        public string? CreatedById { get; set; }                    // NULL = khách vãng lai
        public virtual ApplicationUser? CreatedBy { get; set; }     // Người tạo ticket (nếu có account)

        public string? AgentId { get; set; }                        // Agent đang xử lý
        public virtual ApplicationUser? Agent { get; set; }         // Navigation tới Agent

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; } = null;

        // NAVIGATION PROPERTIES
        // THAY 4 DÒNG CŨ BẰNG 4 DÒNG NÀY (chỉ bỏ [NotMapped] đi thôi!)
        public virtual TicketCategory? Category { get; set; }
        public virtual TicketPriority? Priority { get; set; }
        public virtual TicketStatus? Status { get; set; }
        public virtual Service? Service { get; set; } // cái này có thể nullable

        public virtual ICollection<Attachment> Attachments { get; set; } = new List<Attachment>();
        public virtual ICollection<Comment> Comments { get; set; } = new List<Comment>();
        public virtual ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
    }
}