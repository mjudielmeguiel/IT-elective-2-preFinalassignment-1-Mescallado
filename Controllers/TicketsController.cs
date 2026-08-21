using Microsoft.AspNetCore.Mvc;
using it_elective_2_prelim_assignment_1_Mescallado.Data;
using Microsoft.EntityFrameworkCore;

namespace it_elective_2_prelim_assignment_1_Mescallado.Controllers
{
    public class TicketsController : Controller
    {
        private readonly HelpDeskContext _context;

        public TicketsController(HelpDeskContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var tickets = _context.Tickets
                .Include(t => t.Requester)
                .Include(t => t.Department)
                .ToList();
            return View(tickets);
        }

        public IActionResult Details(int id)
        {
            var ticket = _context.Tickets
                .Include(t => t.Requester)
                .Include(t => t.AssignedTo)
                .Include(t => t.Department)
                .Include(t => t.Comments).ThenInclude(c => c.Employee)
                .Include(t => t.Attachments)
                .Include(t => t.TicketTags).ThenInclude(tt => tt.Tag)
                .FirstOrDefault(t => t.Id == id);

            if (ticket == null)
                return NotFound();

            return View(ticket);
        }
    }
}