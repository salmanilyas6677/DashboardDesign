using DashboardDesign.Data;
using DashboardDesign.Models;
using Microsoft.AspNetCore.Mvc;

namespace DashboardDesign.Controllers
{
    public class ClassController : Controller
    {
        private readonly AddStudentDbContext _context;


        public ClassController(AddStudentDbContext context)
        {
            _context = context;
        }
        // Open Add Class Form
        [HttpGet]
        public IActionResult AddClass()
        {
            return View();
        }
        // Save Class
        [HttpPost]
        public async Task<IActionResult> AddClass(AddClassModel modell)
        {

            if (!ModelState.IsValid)
            {
                return Json(new
                {
                    success = false,
                    message = "Please enter class name"
                });
            }



            _context.Class.Add(modell);

            await _context.SaveChangesAsync();



            return Json(new
            {
                success = true,
                message = "Class added successfully!"
            });

        }
        [HttpGet]
        public IActionResult AllClass()
        {
            var Classs = _context.Class.ToList();
            return View(Classs);
        }


    }
}