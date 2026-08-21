using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace it_elective_2_prelim_assignment_1_Mescallado.Models
{
    [Table("TeamMembers")]
    public class TeamMember
    {
        [Key, Column(Order = 0)]
        public int TeamId { get; set; }

        [Key, Column(Order = 1)]
        public int EmployeeId { get; set; }

        [ForeignKey(nameof(TeamId))]
        public Team Team { get; set; } = null!;

        [ForeignKey(nameof(EmployeeId))]
        public Employee Employee { get; set; } = null!;
    }
}