using System.Diagnostics;
using age_mate.Models;
using Microsoft.AspNetCore.Mvc;

namespace age_mate.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            // Creating an instance of AgeDetails and initializing it with some values
            AgeDetails ageDetails = new AgeDetails(25, 30);

            // Passing the model to the view
            return View(ageDetails);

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
