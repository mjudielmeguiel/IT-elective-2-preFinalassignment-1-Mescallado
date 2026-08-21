using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace it_elective_2_prelim_assignment_1_Mescallado.Models
{
    [Table("TicketCategories")]
    public class TicketCategory
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public int? ParentId { get; set; }

        [ForeignKey(nameof(ParentId))]
        public TicketCategory? Parent { get; set; }

        public ICollection<TicketCategory> Children { get; set; } = new List<TicketCategory>();
        public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
    }
}