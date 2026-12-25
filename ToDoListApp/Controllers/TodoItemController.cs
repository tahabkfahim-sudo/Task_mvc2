using Microsoft.AspNetCore.Mvc;
using ToDoListApp.Data;
using ToDoListApp.Models;
using ToDoListApp.ViewModels;

namespace ToDoListApp.Controllers
{
    public class TodoItemController : Controller
    {
        private const int PageSize = 5;
        private const long MaxFileSize = 10 * 1024 * 1024; // 10 MB
        private static readonly string[] AllowedExtensions =
            { ".pdf", ".jpg", ".jpeg", ".png", ".docx", ".xlsx", ".txt", ".zip" };

        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env; // عشان نعرف مكان wwwroot

        public TodoItemController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // ================= عرض + بحث + Pagination =================
        // GET: /TodoItem
        public IActionResult Index(TodoFilterVM filter)
        {
            var items = _context.TodoItems.AsQueryable();

            // 1. البحث بالتاريخ
            if (filter.SearchDeadline.HasValue)
            {
                var date = filter.SearchDeadline.Value.Date;
                items = items.Where(t => t.Deadline.Date == date);
            }

            // 2. العدّ قبل التقسيم
            int totalPages = (int)Math.Ceiling(items.Count() * 1.0 / PageSize);

            // لو الرقم اللي في الرابط مش موجود، روح لأقرب صفحة
            if (filter.CurrentPage > totalPages) filter.CurrentPage = totalPages;
            if (filter.CurrentPage < 1) filter.CurrentPage = 1;

            // 3. التقسيم
            items = items
                .OrderBy(t => t.Deadline)
                .ThenBy(t => t.Id)
                .Skip((filter.CurrentPage - 1) * PageSize)
                .Take(PageSize);

            ViewBag.TotalPages = totalPages;
            ViewBag.CurrentPage = filter.CurrentPage;
            ViewBag.SearchDeadline = filter.SearchDeadline?.ToString("yyyy-MM-dd");

            return View(items.ToList());
        }

        // ================= إضافة =================
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("Title,Description,Deadline")] TodoItem item, IFormFile? file)
        {
            CheckFile(file);
            if (!ModelState.IsValid) return View(item);

            if (file != null)
                item.FilePath = SaveFile(file);

            _context.TodoItems.Add(item);
            _context.SaveChanges();

            TempData["Success"] = "Task added.";
            return RedirectToAction(nameof(Index));
        }

        // ================= تعديل =================
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var item = _context.TodoItems.Find(id);
            if (item == null) return NotFound();

            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit([Bind("Id,Title,Description,Deadline")] TodoItem item, IFormFile? file)
        {
            // بنجيب المهمة القديمة ونعدّل عليها، عشان اسم الملف القديم ميضيعش
            var oldItem = _context.TodoItems.Find(item.Id);
            if (oldItem == null) return NotFound();

            CheckFile(file);
            if (!ModelState.IsValid)
            {
                item.FilePath = oldItem.FilePath;
                return View(item);
            }

            oldItem.Title = item.Title;
            oldItem.Description = item.Description;
            oldItem.Deadline = item.Deadline;

            string? replacedFile = null;
            if (file != null)
            {
                replacedFile = oldItem.FilePath;
                oldItem.FilePath = SaveFile(file);
            }

            _context.SaveChanges();
            DeleteFile(replacedFile); // امسح الملف القديم بعد ما الجديد يتحفظ

            TempData["Success"] = "Task updated.";
            return RedirectToAction(nameof(Index));
        }

        // ================= مسح =================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var item = _context.TodoItems.Find(id);
            if (item == null) return NotFound();

            _context.TodoItems.Remove(item);
            _context.SaveChanges();
            DeleteFile(item.FilePath);

            TempData["Success"] = "Task deleted.";
            return RedirectToAction(nameof(Index));
        }

        // ================= دوال مساعدة للملفات =================

        // بتتأكد إن الملف نوعه وحجمه مسموح بيهم
        private void CheckFile(IFormFile? file)
        {
            if (file == null) return; // الملف اختياري

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!AllowedExtensions.Contains(extension))
                ModelState.AddModelError("file", "This file type is not allowed.");
            else if (file.Length > MaxFileSize)
                ModelState.AddModelError("file", "The file must be 10 MB or less.");
        }

        // بتحفظ الملف في wwwroot/files وبترجع اسمه الجديد
        private string SaveFile(IFormFile file)
        {
            var folder = Path.Combine(_env.WebRootPath, "files");
            Directory.CreateDirectory(folder);

            // اسم جديد لكل ملف، عشان ملفين بنفس الاسم ميمسحوش بعض
            var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName).ToLowerInvariant();

            using var stream = new FileStream(Path.Combine(folder, fileName), FileMode.Create);
            file.CopyTo(stream);

            return fileName;
        }

        private void DeleteFile(string? fileName)
        {
            if (string.IsNullOrEmpty(fileName)) return;

            var path = Path.Combine(_env.WebRootPath, "files", fileName);
            if (System.IO.File.Exists(path))
                System.IO.File.Delete(path);
        }
    }
}
