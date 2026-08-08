using DashboardDesign.Data;
using DashboardDesign.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace DashboardDesign.Controllers
{
    public class AttendanceController : Controller
    {
        private readonly AddStudentDbContext _context;

        public AttendanceController(AddStudentDbContext context)
        {
            _context = context;
        }

        // =====================================
        // Attendance Entry Page Open
        // =====================================
        [HttpGet]
        public IActionResult Attendance()
        {
            LoadDropdowns();
            return View(new List<AttendanceGridModel>());
        }

        // =====================================
        // Load Class & Section Dropdown
        // =====================================
        private void LoadDropdowns()
        {
            ViewBag.ClassList = _context.Class
                .Select(x => new SelectListItem
                {
                    Value = x.AcID.ToString(),
                    Text = x.AcName
                })
                .ToList();

            ViewBag.SectionList = _context.Section
                .Select(x => new SelectListItem
                {
                    Value = x.s_Id.ToString(),
                    Text = x.s_Name
                })
                .ToList();
        }

        // =====================================
        // Load Student / Teacher Attendance Grid
        // =====================================
        [HttpGet]
        public async Task<IActionResult> LoadAttendance(
            string attendanceType,
            int classId,
            DateTime attendanceDate)
        {
            List<AttendanceGridModel> data;

            if (attendanceType == "Student")
            {
                data = await _context.AttendanceGrid
                    .FromSqlRaw(
                        @"EXEC sp_GetStudentAttendance
                        @ClassID={0},
                        @AttendanceDate={1}",
                        classId,
                        attendanceDate
                    )
                    .ToListAsync();
            }
            else
            {
                data = await _context.AttendanceGrid
                    .FromSqlRaw(
                        @"EXEC sp_GetTeacherAttendance
                        @AttendanceDate={0}",
                        attendanceDate
                    )
                    .ToListAsync();
            }

            return Json(data);
        }

        // =====================================
        // Save / Update Attendance
        // =====================================
        [HttpPost]
        public async Task<IActionResult> SaveAttendance(
            [FromBody] AttendanceSaveModel model)
        {
            foreach (var item in model.AttendanceData)
            {
                await _context.Database.ExecuteSqlRawAsync(
                    @"EXEC sp_ManageAttendance
                    @Action='INSERT',
                    @AttendanceType={0},
                    @PersonID={1},
                    @AttendanceDate={2},
                    @ClassID={3},
                    @SectionID={4},
                    @Status={5},
                    @Remarks={6}",
                    model.AttendanceType,
                    item.PersonID,
                    model.AttendanceDate,
                    model.ClassID,
                    model.SectionID,
                    item.Status,
                    item.Remarks
                );
            }

            return Json(new
            {
                success = true,
                message = "Attendance saved successfully"
            });
        }

        // =====================================
        // Attendance Report Page Open
        // =====================================
        [HttpGet]
        public IActionResult AttendanceReport()
        {
            LoadDropdowns();
            return View(new List<AttendanceReportModel>());
        }

        // =====================================
        // Load Attendance Report
        // =====================================
        [HttpGet]
        public async Task<IActionResult> LoadAttendanceReport(
            string attendanceType,
            DateTime attendanceDate,
            int? classID,
            int? sectionID)
        {
            var data = await _context.AttendanceReport
                .FromSqlRaw(
                    @"EXEC sp_GetAttendanceReport
                    @AttendanceType={0},
                    @AttendanceDate={1},
                    @ClassID={2},
                    @SectionID={3}",
                    attendanceType,
                    attendanceDate,
                    classID,
                    sectionID
                )
                .ToListAsync();

            return Json(data);
        }

        // =====================================
        // Attendance Summary Page Open
        // =====================================
        [HttpGet]
        public IActionResult AttendanceSummary()
        {
            LoadDropdowns();
            return View(new List<AttendanceSummaryModel>());
        }

        // =====================================
        // Load Attendance Summary - SIRF YAHAN CHANGE
        // =====================================
        [HttpGet]
        public async Task<IActionResult> LoadAttendanceSummary(
            string attendanceType,
            string fromDate,
            string toDate,
            string classID,
            string sectionID)
        {
            try
            {
                // Parse dates
                DateTime from = DateTime.Parse(fromDate);
                DateTime to = DateTime.Parse(toDate);

                // Parse IDs - null if empty
                int? classId = string.IsNullOrEmpty(classID) ? (int?)null : int.Parse(classID);
                int? sectionId = string.IsNullOrEmpty(sectionID) ? (int?)null : int.Parse(sectionID);

                List<AttendanceSummaryModel> data;

                // Student Attendance Summary
                if (attendanceType == "Student")
                {
                    data = await _context.AttendanceSummary
                        .FromSqlRaw(
                            @"EXEC sp_GetAttendanceSummary
                            @AttendanceType={0},
                            @FromDate={1},
                            @ToDate={2},
                            @ClassID={3},
                            @SectionID={4}",
                            attendanceType,
                            from,
                            to,
                            classId ?? (object)DBNull.Value,
                            sectionId ?? (object)DBNull.Value
                        )
                        .ToListAsync();
                }
                else // Teacher Attendance Summary
                {
                    data = await _context.AttendanceSummary
                        .FromSqlRaw(
                            @"EXEC sp_GetTeacherAttendanceSummary
                            @AttendanceType={0},
                            @FromDate={1},
                            @ToDate={2},
                            @ClassID={3},
                            @SectionID={4}",
                            attendanceType,
                            from,
                            to,
                            classId ?? (object)DBNull.Value,
                            sectionId ?? (object)DBNull.Value
                        )
                        .ToListAsync();
                }

                return Json(data);
            }
            catch (Exception ex)
            {
                // Log error
                Console.WriteLine($"Error in LoadAttendanceSummary: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");

                // Return empty list on error
                return Json(new List<AttendanceSummaryModel>());
            }
        }


        [HttpGet]
        public IActionResult StudentAttendanceReport()
        {
            try
            {
                // Load Classes for dropdown
                ViewBag.ClassList = _context.Class
                    .Select(x => new SelectListItem
                    {
                        Value = x.AcID.ToString(),
                        Text = x.AcName
                    })
                    .ToList();

                return View();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in StudentAttendanceReport: {ex.Message}");
                return View();
            }
        }

        // =====================================
        // Get Students by Class - FIXED
        // =====================================
        [HttpGet]
        public async Task<IActionResult> GetStudentsByClass(int classId)
        {
            try
            {
                Console.WriteLine($"GetStudentsByClass called with classId: {classId}");

                if (classId <= 0)
                {
                    return Json(new List<object>());
                }

                var students = await _context.Students
                    .Where(s => s.ClassID == classId)
                    .Select(s => new
                    {
                        StudentID = s.Id,  // ✅ Property name sahi hai
                        Name = s.Name,
                        RollNumber = s.RollNumber,
                        ClassName = _context.Class
                            .Where(c => c.AcID == s.ClassID)
                            .Select(c => c.AcName)
                            .FirstOrDefault() ?? "",
                        SectionName = _context.Section
                            .Where(sec => sec.s_Id == s.Id)
                            .Select(sec => sec.s_Name)
                            .FirstOrDefault() ?? ""
                    })
                    .OrderBy(s => s.RollNumber)
                    .ToListAsync();

                Console.WriteLine($"Found {students.Count} students");
                return Json(students);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetStudentsByClass: {ex.Message}");
                return Json(new List<object>());
            }
        }
        [HttpGet]
        public async Task<IActionResult> LoadStudentAttendanceReport(
      int studentID,
      string fromDate,
      string toDate)
        {
            try
            {
                Console.WriteLine($"LoadStudentAttendanceReport called with studentID: {studentID}, fromDate: {fromDate}, toDate: {toDate}");

                if (studentID <= 0)
                {
                    Console.WriteLine("Invalid studentID");
                    return Json(new List<StudentAttendanceReportModel>());
                }

                DateTime from = DateTime.Parse(fromDate);
                DateTime to = DateTime.Parse(toDate);

                // Student info
                var student = await _context.Students
                    .Where(s => s.Id == studentID)
                    .Select(s => new
                    {
                        s.RollNumber,
                        s.Name,
                        ClassName = _context.Class
                            .Where(c => c.AcID == s.ClassID)
                            .Select(c => c.AcName)
                            .FirstOrDefault() ?? "",
                        SectionName = _context.Section
                            .Where(sec => sec.s_Id == s.Id)
                            .Select(sec => sec.s_Name)
                            .FirstOrDefault() ?? ""
                    })
                    .FirstOrDefaultAsync();

                if (student == null)
                {
                    Console.WriteLine("Student not found");
                    return Json(new List<StudentAttendanceReportModel>());
                }

                // ⚠️ IMPORTANT: pehle raw records nikalo (DB se as-is)
                var rawRecords = await _context.Attendance
                    .Where(a => a.PersonID == studentID &&
                                a.AttendanceType == "Student" &&
                                a.AttendanceDate >= from &&
                                a.AttendanceDate <= to)
                    .OrderByDescending(a => a.AttendanceDate)
                    .ToListAsync();

                Console.WriteLine($"Found {rawRecords.Count} raw attendance records");
                // Debug: dekho asal me Status me kya value aa rahi hai
                foreach (var r in rawRecords)
                    Console.WriteLine($"Raw Status = '{r.Status}'");

                // Ab normalize karke model banao (ye ab in-memory hai, .ToList() ke baad)
                var records = rawRecords.Select(a => new StudentAttendanceReportModel
                {
                    RollNumber = student.RollNumber,
                    Name = student.Name,
                    ClassName = student.ClassName,
                    SectionName = student.SectionName,
                    AttendanceDate = a.AttendanceDate,
                    Status = NormalizeStatus(a.Status),
                    Remarks = a.Remarks ?? "",
                    DayName = a.AttendanceDate.DayOfWeek.ToString()
                }).ToList();

                // Calculate Summary (ab ye sahi match karega)
                var totalDays = records.Count;
                var presentDays = records.Count(a => a.Status == "Present");
                var absentDays = records.Count(a => a.Status == "Absent");
                var lateDays = records.Count(a => a.Status == "Late");
                var holidayDays = records.Count(a => a.Status == "Holiday");
                var percentage = totalDays > 0 ? (presentDays * 100.0 / totalDays) : 0;

                Console.WriteLine($"Summary: Total={totalDays}, Present={presentDays}, Absent={absentDays}, Late={lateDays}, Holiday={holidayDays}, Percentage={percentage}");

                var summary = new StudentAttendanceReportModel
                {
                    RollNumber = student.RollNumber,
                    Name = student.Name,
                    ClassName = student.ClassName,
                    SectionName = student.SectionName,
                    AttendanceDate = null,
                    Status = null,
                    Remarks = null,
                    DayName = null,
                    TotalDays = totalDays,
                    PresentDays = presentDays,
                    AbsentDays = absentDays,
                    LateDays = lateDays,
                    HolidayDays = holidayDays,
                    AttendancePercentage = Math.Round(percentage, 2)
                };

                records.Add(summary);

                return Json(records);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in LoadStudentAttendanceReport: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                return Json(new List<StudentAttendanceReportModel>());
            }
        }

        private string NormalizeStatus(string status)
        {
            if (string.IsNullOrWhiteSpace(status)) return "Absent";

            switch (status.Trim().ToUpper())
            {
                case "P": return "Present";
                case "A": return "Absent";
                case "L": return "Leave";   // ⚠️ Leave, Late nahi
                case "LT": return "Late";   // ⚠️ Late ye hai
                case "H": return "Holiday";
                default: return status;
            }
        }

    }
}