using it_elective_2_prelim_assignment_1_Mescallado.Data;
using Microsoft.AspNetCore.Mvc;

namespace it_elective_2_prelim_assignment_1_Mescallado.Controllers
{
    public class CustomersController : Controller
    {
        private readonly HelpDeskContext _context;

        public CustomersController(HelpDeskContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var customers = _context.Customers.ToList();
            return View(customers);
        }
    }
}