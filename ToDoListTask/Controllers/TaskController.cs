using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ToDoListTask.DataConnection;
using ToDoListTask.Models;

namespace ToDoListTask.Controllers
{
    public class TaskController : Controller
    {
        private ToDoListDbContext _context = new ToDoListDbContext();
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View(new Models.Task());
        }
        [HttpPost]
        public IActionResult Create(Models.Task task , IFormFile? file)
        {
            if(!ModelState.IsValid)
            {
                return View(task);
            }
            if (file is not null)
            {
                if (file.Length > 0)
                {
                    var fileName = Guid.NewGuid().ToString() + "-" + file.FileName;
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Files", fileName);
                    using (var stream = System.IO.File.Create(filePath))
                    {
                        file.CopyTo(stream);
                    }
                    task.FileName = fileName;
                }
            }
            var ModifiedDateTime = task.DeadLine.ToString("yyyy-MM-dd HH:mm:ss");
            task.DeadLine = Convert.ToDateTime(ModifiedDateTime);
            _context.Tasks.Add(task);
            _context.SaveChanges();
            TempData["Success"] = "Task Created Successfully";
            return RedirectToAction(nameof(Index),"Home");
        }

        [HttpGet]
        public IActionResult Update(int id)
        {
            var task = _context.Tasks.FirstOrDefault(t=>t.Id == id);
            return View(task);
        }
        [HttpPost]
        public IActionResult Update(Models.Task task , IFormFile? NewFile)
        {
            if (!ModelState.IsValid)
            {
                return View(task);
            }
            var existingTask = _context.Tasks.AsNoTracking().FirstOrDefault(t => t.Id == task.Id);
            if (NewFile is not null)
            {
                var fileName = Guid.NewGuid().ToString() + "-" + NewFile.FileName;
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Files", fileName);
                using (var stream = System.IO.File.Create(filePath))
                {
                    NewFile.CopyTo(stream);
                }
                task.FileName = fileName;
                    if (existingTask.FileName is not null)
                     {
                    var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Files", existingTask.FileName);
                       if (System.IO.File.Exists(oldFilePath))
                      {
                        System.IO.File.Delete(oldFilePath);
                       }
                    }
            }
            else
            {
                task.FileName = existingTask.FileName;
            }
            _context.Tasks.Update(task);
            _context.SaveChanges();
            TempData["Success"] = "Task updated successfully ✅";
            return RedirectToAction(nameof(Index), "Home");
        }

        public IActionResult Delete(int id)
        {
            var task = _context.Tasks.FirstOrDefault(t => t.Id == id);
            if (task.FileName is not null)
            {
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Files", task.FileName);
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
            }
            _context.Tasks.Remove(task);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index), "Home");
        }
    }
}
