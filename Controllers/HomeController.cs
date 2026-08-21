using it_elective_2_prelim_assignment_1_Mescallado.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace it_elective_2_prelim_assignment_1_Mescallado.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
