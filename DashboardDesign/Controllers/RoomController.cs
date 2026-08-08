using DashboardDesign.Data;
using DashboardDesign.Models;
using Microsoft.AspNetCore.Mvc;

namespace DashboardDesign.Controllers
{
    public class RoomController : Controller
    {
        private readonly AddStudentDbContext _context;


        public RoomController(AddStudentDbContext context)
        {
            _context = context;
        }
        // Open Add Class Form
        [HttpGet]
        public IActionResult AddRoom()
        {
            return View();
        }
        // Save Class
        [HttpPost]
        public async Task<IActionResult> AddRoom(AddRoomModel modell)
        {

            if (!ModelState.IsValid)
            {
                return Json(new
                {
                    success = false,
                    message = "Please enter class name"
                });
            }
            _context.Room.Add(modell);
            await _context.SaveChangesAsync();
            return Json(new
            {
                success = true,
                message = "Class added successfully!"
            });
        }
        [HttpGet]
        public IActionResult AllRoom()
        {
            var Classs = _context.Room.ToList();
            return View(Classs);
        }
    }
}