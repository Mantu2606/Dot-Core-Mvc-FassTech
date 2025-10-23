using CrudPract_mvc.Data;
using CrudPract_mvc.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CrudPract_mvc.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _hostEnvironment;

        public EmployeeController(ApplicationDbContext context, IWebHostEnvironment hostEnvironment)
        {
            _context = context;
            _hostEnvironment = hostEnvironment;
        }

        // GET: Employee
        public async Task<IActionResult> Index()
        {
            var employees = await _context.Employees
                .Include(e => e.Department)
                .Include(e => e.EmployeeSkills)
                    .ThenInclude(es => es.Skill)
                .ToListAsync();
            return View(employees);
        }

        // GET: Employee/Create
        public async Task<IActionResult> Create()
        {
            ViewData["Departments"] = await _context.Departments.ToListAsync();
            ViewData["Skills"] = await _context.Skills.ToListAsync();
            return View();
        }


        // POST: Employee/Create

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Employee employee, int[] selectedSkills, IFormFile? profileImage)
        {
            // Short upload code
            var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images");
            Directory.CreateDirectory(uploadPath); // auto create folder if not exist

            if (profileImage != null)
            {
                var fileName = Path.GetFileName(profileImage.FileName);
                var filePath = Path.Combine(uploadPath, fileName);
                using var stream = new FileStream(filePath, FileMode.Create);
                await profileImage.CopyToAsync(stream);
                employee.ProfileImage = "/images/" + fileName;
            }

            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();

            foreach (var skillId in selectedSkills)
            {
                _context.EmployeeSkills.Add(new EmployeeSkill
                {
                    EmployeeId = employee.Id,
                    SkillId = skillId
                });
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Employee/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var employee = await _context.Employees
                .Include(e => e.EmployeeSkills)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (employee == null) return NotFound();

            ViewData["Departments"] = await _context.Departments.ToListAsync();
            ViewData["Skills"] = await _context.Skills.ToListAsync();
            return View(employee);
        }

        // POST: Employee/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Employee employee, int[] selectedSkills, IFormFile? profileImage)
        {
            if (id != employee.Id) return NotFound();

            //if (ModelState.IsValid)
            //{
                // Handle image upload (optional)
                if (profileImage != null)
                {
                    string wwwRootPath = _hostEnvironment.WebRootPath;
                    string fileName = Path.GetFileNameWithoutExtension(profileImage.FileName);
                    string extension = Path.GetExtension(profileImage.FileName);
                    string path = Path.Combine(wwwRootPath, "uploads", fileName + extension);
                    using (var fileStream = new FileStream(path, FileMode.Create))
                    {
                        await profileImage.CopyToAsync(fileStream);
                    }
                    employee.ProfileImage = "uploads/" + fileName + extension;
                }

                // Update employee
                _context.Update(employee);

                // Update EmployeeSkills
                var existingSkills = _context.EmployeeSkills.Where(es => es.EmployeeId == id);
                _context.EmployeeSkills.RemoveRange(existingSkills);

                foreach (var skillId in selectedSkills)
                {
                    _context.EmployeeSkills.Add(new EmployeeSkill
                    {
                        EmployeeId = id,
                        SkillId = skillId
                    });
                }

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            //}

            ViewData["Departments"] = await _context.Departments.ToListAsync();
            ViewData["Skills"] = await _context.Skills.ToListAsync();
            return View(employee);
        }

        // GET: Employee/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var employee = await _context.Employees
                .Include(e => e.Department)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (employee == null) return NotFound();

            return View(employee);
        }

        // POST: Employee/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
