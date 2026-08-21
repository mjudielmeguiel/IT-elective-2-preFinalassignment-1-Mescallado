using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace it_elective_2_prelim_assignment_1_Mescallado.Models
{
    [Table("Tickets")]
    public class Ticket
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required]
        [StringLength(50)]
        public string Status { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Priority { get; set; } = string.Empty;

        // ✅ TEXT sa database kaya string
        public string? CreatedAt { get; set; }
        public string? UpdatedAt { get; set; }

        // ❌ WALANG DueDate — wala sa database!

        public int? RequesterId { get; set; }
        [ForeignKey(nameof(RequesterId))]
        public Customer? Requester { get; set; }

        public int? AssignedToId { get; set; }
        [ForeignKey(nameof(AssignedToId))]
        public Employee? AssignedTo { get; set; }

        // ❌ WALANG Category — WALA PA NATUTUKOY NA KOLUM SA DATABASE!

        public int? DepartmentId { get; set; }
        [ForeignKey(nameof(DepartmentId))]
        public Department? Department { get; set; }

        public ICollection<TicketComment> Comments { get; set; } = new List<TicketComment>();
        public ICollection<TicketAttachment> Attachments { get; set; } = new List<TicketAttachment>();
        public ICollection<TicketTag> TicketTags { get; set; } = new List<TicketTag>();
    }
}