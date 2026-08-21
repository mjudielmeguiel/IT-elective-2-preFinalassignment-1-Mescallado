using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace it_elective_2_prelim_assignment_1_Mescallado.Models
{
    [Table("TicketPriorities")]
    public class TicketPriority
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;

        public int Level { get; set; }

        public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
    }
}