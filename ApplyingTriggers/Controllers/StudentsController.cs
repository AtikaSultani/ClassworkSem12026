using ApplyingTriggers.Interfaces;
using ApplyingTriggers.Models;
using ApplyingTriggers.Models.ViewModel;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.IO;

namespace ApplyingTriggers.Controllers
{
    public class StudentsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public StudentsController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // GET: Students
        public async Task<IActionResult> Index()
        {
            return View(await _context.Students.ToListAsync());
        }

        public IActionResult NotifyFeePending(int id)
        {
            IFeeNotifier notifier = new Services.EmailNotifier(_context);

            string result = notifier.NotifyFees(id);

            ViewBag.AlertMessage = result;

            return View("NotifyFees");
        }

        public IActionResult NotifySMS(int id)
        {
            IFeeNotifier notifier = new Services.SMSNotifier(_context);

            string result = notifier.NotifyFees(id);

            ViewBag.AlertMessage = result;

            return View("NotifyFeeSMS");
        }

        // GET: Students/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var student = await _context.Students
                .FirstOrDefaultAsync(m => m.StudentId == id);

            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }

        // GET: Students/Create
        public IActionResult Create()
        {
            var model = new StudentCreateViewModel
            {
                Courses = _context.CourseDetails.Select(c => new SelectListItem
                {
                    Value = c.CourseCode,
                    Text = c.CourseName
                }).ToList()
            };

            return View(model);
        }

        // POST: Students/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            StudentCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.Courses = _context.CourseDetails
                    .Select(c => new SelectListItem
                    {
                        Value = c.CourseCode,
                        Text = c.CourseName
                    }).ToList();

                return View(model);
            }

            // if valid
            var courseFee = await _context.CourseDetails
                .Where(c => c.CourseCode == model.CourseCode)
                .Select(c => c.Price)
                .FirstOrDefaultAsync();

            string safeFileName = "";

          

            if (model.Photo != null)
            {
                // 1. Check if file is empty
                if (model.Photo.Length == 0)
                {
                    ModelState.AddModelError("Photo", "The file is empty.");

                    return View(model);
                }

                // 2. Check file size (max 50 MB)
                long maxFileSize = 50 * 1024 * 1024;

                if (model.Photo.Length > maxFileSize)
                {
                    ModelState.AddModelError("Photo", "File size exceeds 50 MB limit.");

                    return View(model);
                }

                // 3. Check file type
                var allowedExtensions =
                    new[] { ".jpg", ".jpeg", ".png", ".gif" };

                var fileExtension =
                    Path.GetExtension(model.Photo.FileName)
                    .ToLowerInvariant();

                if (!allowedExtensions.Contains(fileExtension))
                {
                    ModelState.AddModelError("Photo", "Invalid file type.");

                    return View(model);
                }

                // 4. Prevent duplicate filenames
                string uploadsFolder =
                    Path.Combine(_env.WebRootPath, "studentphotos");

                Directory.CreateDirectory(uploadsFolder);

                string fileNameWithoutExt =
                    Path.GetFileNameWithoutExtension(model.Photo.FileName);

                safeFileName =
                    fileNameWithoutExt + fileExtension;

                string filePath =
                    Path.Combine(uploadsFolder, safeFileName);

                int counter = 1;

                while (System.IO.File.Exists(filePath))
                {
                    safeFileName =
                        $"{fileNameWithoutExt}_{counter}{fileExtension}";

                    filePath =
                        Path.Combine(uploadsFolder, safeFileName);

                    counter++;
                }

                // Save image
                using (var stream =
                    new FileStream(filePath, FileMode.Create))
                {
                    await model.Photo.CopyToAsync(stream);
                }
            }

            var student = new Students
            {
                StudentId = model.StudentId,
                FirstName = model.FirstName,
                LastName = model.LastName,
                CourseCode = model.CourseCode,
                Email = model.Email,
                Phone = model.Phone,
                FeePending = courseFee,
                PhotoPath = string.IsNullOrEmpty(safeFileName)
                    ? null
                    : "/studentphotos/" + safeFileName
            };

            _context.Add(student);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        public IActionResult GetCourseFee(string courseCode)
        {
            var price = _context.CourseDetails
                .Where(c => c.CourseCode == courseCode)
                .Select(c => c.Price)
                .FirstOrDefault();

            return Json(price);
        }

        // GET: Students/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var student = await _context.Students.FindAsync(id);

            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }

        // POST: Students/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            Students student,
            IFormFile? photo,
            bool removePhoto)
        {
            if (id != student.StudentId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // get existing student
                    var existingStudent =
                        await _context.Students.FindAsync(id);

                    if (existingStudent == null)
                    {
                        return NotFound();
                    }

                    // remove existing photo
                    if (removePhoto)
                    {
                        existingStudent.PhotoPath = null;
                    }

                    // upload new photo
                    if (photo != null && photo.Length > 0)
                    {
                        string uploadsFolder =
                            Path.Combine(_env.WebRootPath, "studentphotos");

                        Directory.CreateDirectory(uploadsFolder);

                        string fileExtension =
                            Path.GetExtension(photo.FileName)
                            .ToLowerInvariant();

                        string fileName =
                            Guid.NewGuid().ToString() + fileExtension;

                        string filePath =
                            Path.Combine(uploadsFolder, fileName);

                        using (var stream =
                            new FileStream(filePath, FileMode.Create))
                        {
                            await photo.CopyToAsync(stream);
                        }

                        existingStudent.PhotoPath =
                            "/studentphotos/" + fileName;
                    }

                    // update fields
                    existingStudent.FirstName = student.FirstName;
                    existingStudent.LastName = student.LastName;
                    existingStudent.CourseCode = student.CourseCode;
                    existingStudent.Email = student.Email;
                    existingStudent.Phone = student.Phone;
                    existingStudent.FeePending = student.FeePending;

                    _context.Update(existingStudent);

                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!StudentExists(student.StudentId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }

                return RedirectToAction(nameof(Index));
            }

            return View(student);
        }

        // GET: Students/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var student = await _context.Students
                .FirstOrDefaultAsync(m => m.StudentId == id);

            if (student == null)
            {
                return NotFound();
            }

            return View(student);
        }

        // POST: Students/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var student = await _context.Students.FindAsync(id);

            if (student != null)
            {
                _context.Students.Remove(student);
            }

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        private bool StudentExists(int id)
        {
            return _context.Students.Any(e => e.StudentId == id);
        }
    }
}