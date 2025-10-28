using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using ToDoListTask.DataConnection;
using ToDoListTask.Models;

namespace ToDoListTask.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        private ToDoListDbContext _context = new ToDoListDbContext();
        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            var tasks = _context.Tasks.AsQueryable();
            ViewBag.UserName = "John Doe";
            return View(tasks.AsEnumerable());
        }

        public IActionResult DownloadFile(string? fileName)
        {
            if(fileName is not null)
            {
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Files", fileName);
                if (System.IO.File.Exists(filePath))
                {
                    var contentType = "application/octet-stream";
                    return File(System.IO.File.ReadAllBytes(filePath), contentType, fileName);
                }
                else
                {
                    TempData["AlertTitle"] = "Missing File!";
                    TempData["AlertMessage"] = "We could not find the file you are looking for.";
                    TempData["AlertIcon"] = "warning";
                    return RedirectToAction(nameof(Index));
                }
            }
            else { 
            TempData["AlertTitle"] = "Missing File!";
            TempData["AlertMessage"] = "We couldn’t find the file you’re looking for.";
            TempData["AlertIcon"] = "warning";
            return RedirectToAction(nameof(Index));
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
