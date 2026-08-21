using Microsoft.AspNetCore.Mvc;
using it_elective_2_prelim_assignment_1_Mescallado.Data;
using Microsoft.EntityFrameworkCore;

namespace it_elective_2_prelim_assignment_1_Mescallado.Controllers
{
    public class EmployeesController : Controller
    {
        private readonly HelpDeskContext _context;

        public EmployeesController(HelpDeskContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var employees = _context.Employees
                .Include(e => e.Department)
                .ToList();
            return View(employees);
        }
    }
}