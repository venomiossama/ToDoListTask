using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ToDoListTask.Data;
using ToDoListTask.Models;
namespace ToDoListTask.Controllers
{
    public class ToDoItemController : Controller
    {
    ApplicationDbContext _context = new ApplicationDbContext();
        public IActionResult Index(DateTime? deadline, int page = 1)
        {
            var tasks = _context.Tasks.AsQueryable();
            if (deadline.HasValue)
            {
                tasks = tasks.Where(t => t.DeadLine.Date == deadline.Value.Date);
            }
            int pagesize = 5;
            int totalitems = tasks.Count();
            int totalPages = (int)Math.Ceiling((double)totalitems / pagesize);
            var pagedtasks = tasks.Skip((page - 1) * pagesize).Take(pagesize).ToList();
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.Deadline = deadline?.ToString("yyyy-MM-dd");
            return View(pagedtasks);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();

        }
        [HttpPost]
        public IActionResult Create(ToDoListTask.Models.Task task, IFormFile? file)
        {
            if (file is not null && file.Length > 0)
            {
                var fileName = Guid.NewGuid().ToString() +"-"+file.FileName;
                var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "files");
                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }
                var filePath = Path.Combine(folderPath, fileName);
                using (var stream = System.IO.File.Create(filePath))
                {
                    file.CopyTo(stream);
                }
                task.File = fileName;
            }

            _context.Tasks.Add(task);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        [HttpGet]
        public IActionResult Update(int id)
        {
            var task = _context.Tasks.FirstOrDefault(t=>t.ID == id);
            if (task == null)
            {
                return NotFound();
            }
            return View(task);
        }
        [HttpPost]
        public IActionResult Update(ToDoListTask.Models.Task task, IFormFile? file)
        {
            var oldTask = _context.Tasks.AsNoTracking().FirstOrDefault(t => t.ID == task.ID);
            if (oldTask is null)
                return NotFound();

            if (file is not null && file.Length > 0)
            {
                var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "files");
                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);
                if (!string.IsNullOrEmpty(oldTask.File))
                {
                    var oldFilePath = Path.Combine(folderPath, oldTask.File);
                    if (System.IO.File.Exists(oldFilePath))
                        System.IO.File.Delete(oldFilePath);
                }
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                var filePath = Path.Combine(folderPath, fileName);
                using (var stream = System.IO.File.Create(filePath))
                {
                    file.CopyTo(stream);
                }

                task.File = fileName;
            }
            else
            {
                task.File = oldTask.File;
            }

            _context.Tasks.Update(task);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Delete(int id)
        {
            var task = _context.Tasks.FirstOrDefault(t => t.ID == id);
            if (task == null)
            {
                return NotFound();
            }
            _context.Tasks.Remove(task);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Download(int id)
        {
            var task = _context.Tasks.FirstOrDefault(t => t.ID == id);
            if (task is null || string.IsNullOrEmpty(task.File))
            {
                return NotFound();
            }
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "files", task.File);

            if (!System.IO.File.Exists(filePath))
            {
                return NotFound();
            }

            var fileBytes = System.IO.File.ReadAllBytes(filePath);
            return File(fileBytes, "application/octet-stream", task.File);
        }

    }
}
