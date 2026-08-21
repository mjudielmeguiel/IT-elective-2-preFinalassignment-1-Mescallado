using Microsoft.AspNetCore.Mvc;
using it_elective_2_prelim_assignment_1_Mescallado.Data;
using Microsoft.EntityFrameworkCore;

namespace it_elective_2_prelim_assignment_1_Mescallado.Controllers
{
    public class DepartmentsController : Controller
    {
        private readonly HelpDeskContext _context;

        public DepartmentsController(HelpDeskContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var departments = _context.Departments
                .Include(d => d.Employees)
                .ToList();
            return View(departments);
        }
    }
}