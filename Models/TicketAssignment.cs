using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace it_elective_2_prelim_assignment_1_Mescallado.Models
{
    [Table("TicketAssignments")]
    public class TicketAssignment
    {
        [Key]
        public int Id { get; set; }

        public int TicketId { get; set; }
        public int EmployeeId { get; set; }
        public bool IsPrimary { get; set; }
        public bool IsActive { get; set; }

        [ForeignKey(nameof(TicketId))]
        public Ticket Ticket { get; set; } = null!;

        [ForeignKey(nameof(EmployeeId))]
        public Employee Employee { get; set; } = null!;
    }
}