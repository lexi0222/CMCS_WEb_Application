using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using user_information.Models;

namespace user_information.Controllers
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
            return View();  // Simply return the view with an empty model for input
        }

        // POST: Home
        [HttpPost]
        public ActionResult Index(UserInfo userInfo)
        {
            if (ModelState.IsValid)
            {
                // Output the user info to the console
                System.Console.WriteLine("User Info: ");
                System.Console.WriteLine("Name: " + userInfo.Name);
                System.Console.WriteLine("Surname: " + userInfo.Surname);

                // You can also pass this model to the view if you want to display a confirmation or the entered data
                return View("UserInfo", userInfo);
            }
            else
            {
                // If the model is invalid, re-display the form with validation messages
                return View(userInfo);
            }
        }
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
