using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TicketSupportWebsite.Models.Entities
{
    public class ApplicationUser : IdentityUser
    {
        // Thông tin cơ bản
        [PersonalData]
        public string FullName { get; set; } = null!;

        [PersonalData]
        public string? Avatar { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }   // NULL = chưa từng cập nhật

        // ============== NAVIGATION - RẤT QUAN TRỌNG ==============
        // 1. Ticket mà user này TẠO (khách có tài khoản)
        public virtual ICollection<Ticket> CreatedTickets { get; set; } = new List<Ticket>();

        // 2. Ticket mà user này ĐƯỢC GÁN xử lý (Agent)
        public virtual ICollection<Ticket> AssignedTickets { get; set; } = new List<Ticket>();
        // Đây là reverse navigation để EF biết CommentedBy (string) trỏ tới User nào

        [InverseProperty("Commenter")]
        public virtual ICollection<Comment> AuthoredComments { get; set; } = new List<Comment>();
    }
}