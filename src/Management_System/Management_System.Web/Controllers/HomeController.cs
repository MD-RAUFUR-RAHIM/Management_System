using System.Diagnostics;
using Management_System.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace Management_System.Web.Controllers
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
            _logger.LogDebug("This is a debug message - should only appear in file");
            _logger.LogInformation("This is an information message - should appear in both file and database");
            _logger.LogWarning("This is a warning message - should appear in both file and database");
            _logger.LogError("This is an error message - should appear in both file and database");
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
