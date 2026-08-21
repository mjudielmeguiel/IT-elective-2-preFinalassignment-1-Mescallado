using Microsoft.AspNetCore.Mvc;
using it_elective_2_prelim_assignment_1_Mescallado.Data;
using Microsoft.EntityFrameworkCore;

namespace it_elective_2_prelim_assignment_1_Mescallado.Controllers
{
    public class TeamsController : Controller
    {
        private readonly HelpDeskContext _context;

        public TeamsController(HelpDeskContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var teams = _context.Teams
                .Include(t => t.Department)
                .Include(t => t.TeamMembers)
                    .ThenInclude(tm => tm.Employee)
                .ToList();
            return View(teams);
        }
    }
}