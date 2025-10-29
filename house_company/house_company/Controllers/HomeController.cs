using System.Diagnostics;
using house_company.Models;
using Microsoft.AspNetCore.Mvc;

namespace house_company.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        [HttpGet]
        public ActionResult Index()
        {
            // Display the form for input
            return View();
        }

        // POST: Home
        [HttpPost]
        public ActionResult Index(HouseInfo houseInfo)
        {
            if (ModelState.IsValid)
            {
                // Output the house info to the console for verification
                System.Console.WriteLine("House Info: ");
                System.Console.WriteLine("House Type: " + houseInfo.HouseType);
                System.Console.WriteLine("Location: " + houseInfo.Location);

                // Return the same model to the view to display the submitted details
                return View("Index", houseInfo);
            }

            // If the model state is not valid, return the form again
            return View(houseInfo);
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
