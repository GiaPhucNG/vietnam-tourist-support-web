using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using TicketSupportWebsite.Models.Entities;

[Table("TicketFeedback")]
public class TicketFeedback
{
    [Key]
    public int FeedbackID { get; set; }

    public int TicketID { get; set; }

    [Range(1, 5)]
    public int Rating { get; set; }

    [StringLength(500)]
    public string? FeedbackText { get; set; }

    public DateTime FeedbackAt { get; set; } = DateTime.Now;

    [Required]
    [StringLength(255)]
    public string FeedbackBy { get; set; } = null!;

    // SỬA DÒNG NÀY: Thay vì ICollection, chỉ cần 1 Ticket
    [ForeignKey("TicketID")]
    public virtual Ticket Ticket { get; set; } = null!;

    // XÓA DÒNG NÀY: public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}