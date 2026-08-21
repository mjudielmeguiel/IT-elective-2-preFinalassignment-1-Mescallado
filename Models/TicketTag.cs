using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace it_elective_2_prelim_assignment_1_Mescallado.Models
{
    [Table("TicketTags")]
    public class TicketTag
    {
        [Key, Column(Order = 0)]
        public int TicketId { get; set; }

        [Key, Column(Order = 1)]
        public int TagId { get; set; }

        [ForeignKey(nameof(TicketId))]
        public Ticket Ticket { get; set; } = null!;

        [ForeignKey(nameof(TagId))]
        public Tag Tag { get; set; } = null!;
    }
}