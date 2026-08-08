using DashboardDesign.Data;
using DashboardDesign.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DashboardDesign.Controllers
{
    public class TeacherController : Controller
    {
        private readonly AddStudentDbContext _context;
        public TeacherController(AddStudentDbContext context)
        {
            _context = context;
        }
        // Open Add Teacher Form
        [HttpGet]
        private void LoadClassDropdown()
        {
            ViewBag.ClassList = _context.Class
            .Select(c => new SelectListItem
            {
                Value = c.AcID.ToString(),
                Text = c.AcName
            })
            .ToList();
        }
        [HttpGet]
        private void LoadSubjectDropdown()
        {
            ViewBag.SubjectList = _context.SubjectModel
                .Select(s => new SelectListItem
                {
                    Value = s.as_ID.ToString(),
                    Text = s.as_SubjectName
                })
                .ToList();
        }
        [HttpGet]
        public IActionResult AddTeacher()
        {
            LoadClassDropdown();
            LoadSubjectDropdown();
            LoadSectionDropdown();
            LoadRoomDropdown();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> AddTeacher(AddTeacherModel model)
        {
            try
            {
                if (model.TeacherDetails == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Teacher Details is null"
                    });
                }


                Console.WriteLine("Teacher Name: " + model.FullName);
                Console.WriteLine("Detail Count: " + model.TeacherDetails.Count);


                _context.Teachers.Add(model);

                await _context.SaveChangesAsync();


                return Json(new
                {
                    success = true,
                    message = "Teacher added successfully!"
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.InnerException?.Message ?? ex.Message
                });
            }
        }
        // List all Teachers (with their teaching details)
        [HttpGet]
        public IActionResult AllTeachers()
        {
            var teachers = _context.Teachers
                .Include(t => t.TeacherDetails)
                .ToList();

            return View(teachers);
        }
        [HttpGet]
        private void LoadSectionDropdown()
        {
            ViewBag.SectionList = _context.Section
            .Select(c => new SelectListItem
            {
                Value = c.s_Id.ToString(),
                Text = c.s_Name
            })
            .ToList();
        }
        [HttpGet]
        private void LoadRoomDropdown()
        {
            ViewBag.RoomList = _context.Room
            .Select(c => new SelectListItem
            {
                Value = c.r_ID.ToString(),
                Text = c.r_Name
            })
            .ToList();
        }

        public IActionResult LiveClassMonitor()
        {
            var data = _context.LiveClassMonitor
                .FromSqlRaw("EXEC sp_GetLiveClassMonitor")
                .ToList();
            ViewBag.ClassList = _context.Set<AddClassModel>()
      .OrderBy(x => x.AcID)
      .Select(x => x.AcName)
      .ToList();

            return View(data);
        }
    }
}