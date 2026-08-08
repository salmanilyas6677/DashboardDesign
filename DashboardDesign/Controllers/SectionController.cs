using DashboardDesign.Data;
using DashboardDesign.Models;
using Microsoft.AspNetCore.Mvc;

namespace DashboardDesign.Controllers
{
    public class SectionController : Controller
    {
        private readonly AddStudentDbContext _context;


        public SectionController(AddStudentDbContext context)
        {
            _context = context;
        }
        // Open Add Class Form
        [HttpGet]
        public IActionResult AddSection()
        {
            return View();
        }
        // Save Section
        [HttpPost]
        public async Task<IActionResult> AddSection(AddSectionModel modell)
        {
            if (!ModelState.IsValid)
            {
                return Json(new
                {
                    success = false,
                    message = "Please enter section name"
                });
            }

            // Duplicate Section Check
            bool exists = _context.Section.Any(x => x.s_Name == modell.s_Name);

            if (exists)
            {
                return Json(new
                {
                    success = false,
                    message = "Section already exists!"
                });
            }

            _context.Section.Add(modell);

            await _context.SaveChangesAsync();

            return Json(new
            {
                success = true,
                message = "Section added successfully!"
            });
        }


        [HttpGet]
        public IActionResult AllSection()
        {
            var sections = _context.Section.ToList();

            return View(sections);
        }

    }
}