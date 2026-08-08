using DashboardDesign.Data;
using DashboardDesign.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace DashboardDesign.Controllers
{
    public class SubjectController : Controller
    {
        private readonly AddStudentDbContext _context;

        public SubjectController(AddStudentDbContext context)
        {
            _context = context;
        }

        // Open Add Subject Form
        [HttpGet]
        public IActionResult AddSubject()
        {
            return View();
        }

        // Save Subject
        [HttpPost]
        public async Task<IActionResult> AddSubject(AddSubjectModel modell)
        {
            if (!ModelState.IsValid)
            {
                return Json(new
                {
                    success = false,
                    message = "Invalid data. Please check the form fields."
                });
            }

            var sw = Stopwatch.StartNew();

            try
            {
                _context.SubjectModel.Add(modell);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                // Log the real error instead of swallowing it
                Console.WriteLine($"Error saving subject: {ex.Message}");

                return Json(new
                {
                    success = false,
                    message = "Something went wrong while saving. Please try again."
                });
            }

            sw.Stop();
            Console.WriteLine($"Save Time: {sw.ElapsedMilliseconds} ms");

            return Json(new
            {
                success = true,
                message = "Subject added successfully!"
            });
        }

        // List All Subjects
        [HttpGet]
        public async Task<IActionResult> AllSubject()
        {
            var classes = await _context.SubjectModel.ToListAsync();
            return View(classes);
        }
    }
}