using DashboardDesign.Data;
using DashboardDesign.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace DashboardDesign.Controllers
{
    public class StudentController : Controller
    {
        private readonly AddStudentDbContext _context;
        private readonly ILogger<StudentController> _logger;
        private readonly IWebHostEnvironment _environment;

        public StudentController(
            AddStudentDbContext context,
            ILogger<StudentController> logger,
            IWebHostEnvironment environment)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _environment = environment ?? throw new ArgumentNullException(nameof(environment));
        }

        //====================================================
        // ALL STUDENT (WITH FEE STATUS)
        //====================================================
        [HttpGet]
        public async Task<IActionResult> AllStudent()
        {
            try
            {
                _logger.LogInformation("========== AllStudent ACTION HIT ==========");

                var students = await _context.Students
                    .AsNoTracking()
                    .Where(s => s.Status == "Active")
                    .Select(s => new StudentListViewModel
                    {
                        Id = s.Id,
                        Name = s.Name,
                        Phone = s.Phone,
                        RollNumber = s.RollNumber,
                        RegistrationNumber = s.RegistrationNumber,
                        Status = s.Status,
                        StudentPic = s.StudentPic,
                        LastPaidDate = s.LastPaidDate,
                        AdmissionDate = s.AdmissionDate,
                        ClassID = s.ClassID,
                        SectionID = s.SectionID,

                        ClassName = _context.Class
                            .Where(c => c.AcID == s.ClassID)
                            .Select(c => c.AcName)
                            .FirstOrDefault(),

                        SectionName = _context.Section
                            .Where(sec => sec.s_Id == s.SectionID)
                            .Select(sec => sec.s_Name)
                            .FirstOrDefault()
                    })
                    .OrderByDescending(x => x.Id)
                    .ToListAsync();

                var feeSettings = await _context.FeeSettings
                    .Where(f => f.IsActive)
                    .ToDictionaryAsync(f => f.ClassID, f => f.MonthlyFee);

                foreach (var student in students)
                {
                    student.MonthlyFee = feeSettings.ContainsKey(student.ClassID)
                        ? feeSettings[student.ClassID]
                        : 0;

                    if (student.AdmissionDate.HasValue)
                    {
                        DateTime startDate;

                        if (student.LastPaidDate.HasValue)
                            startDate = student.LastPaidDate.Value.AddMonths(1);
                        else
                            startDate = student.AdmissionDate.Value;

                        DateTime today = DateTime.Now;
                        DateTime start = new DateTime(startDate.Year, startDate.Month, 1);
                        DateTime end = new DateTime(today.Year, today.Month, 1);

                        if (start <= end)
                        {
                            int months = ((end.Year - start.Year) * 12) + (end.Month - start.Month);

                            if (startDate.Day > 1 && startDate.Month == today.Month && startDate.Year == today.Year)
                                months += 1;

                            student.PendingMonths = months > 0 ? months : 0;
                        }

                        student.TotalPending = student.PendingMonths * student.MonthlyFee;
                    }

                    student.LastPaidMonthDisplay = student.LastPaidDate.HasValue
                        ? student.LastPaidDate.Value.ToString("MMMM yyyy")
                        : "Never Paid";
                }

                ViewBag.ClassList = await _context.Class
                    .Select(x => x.AcName)
                    .Distinct()
                    .ToListAsync();

                _logger.LogInformation("Total Students Loaded : {count}", students.Count);

                return View(students);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "All Student Load Error");

                // 🔍 FULL DETAIL SCREEN PE DIKHAO
                var sb = new System.Text.StringBuilder();
                sb.AppendLine("========== ERROR DETAIL ==========");
                sb.AppendLine("TYPE: " + ex.GetType().FullName);
                sb.AppendLine("MESSAGE: " + ex.Message);
                sb.AppendLine();
                sb.AppendLine("INNER EXCEPTION: " + (ex.InnerException?.Message ?? "None"));
                sb.AppendLine();
                sb.AppendLine("STACK TRACE:");
                sb.AppendLine(ex.StackTrace);

                return Content(sb.ToString());
            }
        }
        //====================================================
        // GET STUDENT BY ID (AJAX) - WITH FEE STATUS
        //====================================================

        [HttpGet]
        public async Task<IActionResult> GetStudent(int id)
        {
            var student = await _context.Students
                .Where(x => x.Id == id)
                .Select(s => new
                {
                    s.Id,
                    s.Name,
                    s.FatherName,
                    s.Phone,
                    s.FatherPhone,
                    s.RollNumber,
                    s.RegistrationNumber,
                    s.StudentPic,
                    s.Barcode,
                    s.ClassID,
                    s.SectionID,
                    s.Gender,
                    s.DateOfBirth,
                    s.Address,
                    s.Status,
                    s.AdmissionDate,
                    s.LastPaidDate,

                    ClassName = _context.Class
                        .Where(c => c.AcID == s.ClassID)
                        .Select(c => c.AcName)
                        .FirstOrDefault(),

                    SectionName = _context.Section
                        .Where(sec => sec.s_Id == s.SectionID)
                        .Select(sec => sec.s_Name)
                        .FirstOrDefault()
                })
                .FirstOrDefaultAsync();

            if (student == null)
            {
                return NotFound();
            }

            // ===== FEE CALCULATION =====
            var feeSettings = await _context.FeeSettings
                .FirstOrDefaultAsync(f => f.ClassID == student.ClassID && f.IsActive);

            decimal monthlyFee = feeSettings?.MonthlyFee ?? 0;
            DateTime today = DateTime.Now;

            // Pending months
            int pendingMonths = 0;
            DateTime startDate;

            if (student.LastPaidDate.HasValue)
            {
                startDate = student.LastPaidDate.Value.AddMonths(1);
            }
            else
            {
                startDate = student.AdmissionDate ?? DateTime.Now;
            }

            DateTime start = new DateTime(startDate.Year, startDate.Month, 1);
            DateTime end = new DateTime(today.Year, today.Month, 1);

            if (start <= end)
            {
                pendingMonths = ((end.Year - start.Year) * 12) + (end.Month - start.Month);

                if (startDate.Day > 1 && startDate.Month == today.Month && startDate.Year == today.Year)
                {
                    pendingMonths += 1;
                }

                pendingMonths = pendingMonths > 0 ? pendingMonths : 0;
            }

            decimal totalPending = pendingMonths * monthlyFee;

            // Late fee
            decimal lateFee = 0;
            bool isOverdue = false;
            int daysOverdue = 0;

            if (student.LastPaidDate.HasValue)
            {
                DateTime lastPaidMonthStart = new DateTime(
                    student.LastPaidDate.Value.Year,
                    student.LastPaidDate.Value.Month,
                    1
                );

                if (lastPaidMonthStart < new DateTime(today.Year, today.Month, 1))
                {
                    isOverdue = true;
                    int dueDay = feeSettings?.DueDay ?? 10;
                    DateTime dueDate = new DateTime(today.Year, today.Month, dueDay);
                    daysOverdue = (today - dueDate).Days;

                    if (daysOverdue > 0)
                    {
                        decimal lateFeePerDay = feeSettings?.LateFeePerDay ?? 50;
                        decimal maxLateFee = feeSettings?.MaxLateFee ?? 1000;
                        lateFee = Math.Min(daysOverdue * lateFeePerDay, maxLateFee);
                    }
                }
            }

            return Json(new
            {
                student = student,
                feeStatus = new
                {
                    monthlyFee = monthlyFee,
                    pendingMonths = pendingMonths,
                    totalPending = totalPending,
                    lateFee = lateFee,
                    netPayable = totalPending + lateFee,
                    isOverdue = isOverdue,
                    daysOverdue = daysOverdue > 0 ? daysOverdue : 0,
                    lastPaidMonth = student.LastPaidDate?.ToString("MMMM yyyy") ?? "Never Paid",
                    dueDate = new DateTime(today.Year, today.Month, feeSettings?.DueDay ?? 10).ToString("dd-MM-yyyy")
                }
            });
        }

        //====================================================
        // GET STUDENT BY BARCODE (AJAX) - WITH FEE STATUS
        //====================================================

        [HttpGet]
        public async Task<IActionResult> GetStudentByBarcode(string barcode)
        {
            if (string.IsNullOrEmpty(barcode))
            {
                return Json(new
                {
                    success = false,
                    message = "Barcode required"
                });
            }

            var student = await _context.Students
                .Where(x => x.Barcode == barcode)
                .Select(s => new
                {
                    s.Id,
                    s.Name,
                    s.FatherName,
                    s.Phone,
                    s.FatherPhone,
                    s.RollNumber,
                    s.RegistrationNumber,
                    s.StudentPic,
                    s.Barcode,
                    s.ClassID,
                    s.SectionID,
                    s.Status,
                    s.AdmissionDate,
                    s.LastPaidDate,

                    ClassName = _context.Class
                        .Where(c => c.AcID == s.ClassID)
                        .Select(c => c.AcName)
                        .FirstOrDefault(),

                    SectionName = _context.Section
                        .Where(sec => sec.s_Id == s.SectionID)
                        .Select(sec => sec.s_Name)
                        .FirstOrDefault()
                })
                .FirstOrDefaultAsync();

            if (student == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Student not found"
                });
            }

            // ===== FEE CALCULATION =====
            var feeSettings = await _context.FeeSettings
                .FirstOrDefaultAsync(f => f.ClassID == student.ClassID && f.IsActive);

            decimal monthlyFee = feeSettings?.MonthlyFee ?? 0;
            DateTime today = DateTime.Now;

            int pendingMonths = 0;
            DateTime startDate;

            if (student.LastPaidDate.HasValue)
            {
                startDate = student.LastPaidDate.Value.AddMonths(1);
            }
            else
            {
                startDate = student.AdmissionDate ?? DateTime.Now;
            }

            DateTime start = new DateTime(startDate.Year, startDate.Month, 1);
            DateTime end = new DateTime(today.Year, today.Month, 1);

            if (start <= end)
            {
                pendingMonths = ((end.Year - start.Year) * 12) + (end.Month - start.Month);

                if (startDate.Day > 1 && startDate.Month == today.Month && startDate.Year == today.Year)
                {
                    pendingMonths += 1;
                }

                pendingMonths = pendingMonths > 0 ? pendingMonths : 0;
            }

            decimal totalPending = pendingMonths * monthlyFee;

            decimal lateFee = 0;
            bool isOverdue = false;
            int daysOverdue = 0;

            if (student.LastPaidDate.HasValue)
            {
                DateTime lastPaidMonthStart = new DateTime(
                    student.LastPaidDate.Value.Year,
                    student.LastPaidDate.Value.Month,
                    1
                );

                if (lastPaidMonthStart < new DateTime(today.Year, today.Month, 1))
                {
                    isOverdue = true;
                    int dueDay = feeSettings?.DueDay ?? 10;
                    DateTime dueDate = new DateTime(today.Year, today.Month, dueDay);
                    daysOverdue = (today - dueDate).Days;

                    if (daysOverdue > 0)
                    {
                        decimal lateFeePerDay = feeSettings?.LateFeePerDay ?? 50;
                        decimal maxLateFee = feeSettings?.MaxLateFee ?? 1000;
                        lateFee = Math.Min(daysOverdue * lateFeePerDay, maxLateFee);
                    }
                }
            }

            return Json(new
            {
                success = true,
                student = student,
                feeStatus = new
                {
                    monthlyFee = monthlyFee,
                    pendingMonths = pendingMonths,
                    totalPending = totalPending,
                    lateFee = lateFee,
                    netPayable = totalPending + lateFee,
                    isOverdue = isOverdue,
                    daysOverdue = daysOverdue > 0 ? daysOverdue : 0,
                    lastPaidMonth = student.LastPaidDate?.ToString("MMMM yyyy") ?? "Never Paid",
                    dueDate = new DateTime(today.Year, today.Month, feeSettings?.DueDay ?? 10).ToString("dd-MM-yyyy")
                }
            });
        }

        //====================================================
        // SEARCH STUDENTS (AJAX)
        //====================================================

        [HttpGet]
        public async Task<IActionResult> SearchStudents(string query)
        {
            try
            {
                if (string.IsNullOrEmpty(query) || query.Length < 2)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Please enter at least 2 characters"
                    });
                }

                var students = await _context.Students
                    .AsNoTracking()
                    .Where(s => s.Status == "Active" &&
                        (s.Name.Contains(query) ||
                         s.RollNumber.Contains(query) ||
                         s.RegistrationNumber.Contains(query) ||
                         s.Barcode.Contains(query) ||
                         s.Phone.Contains(query)))
                    .Select(s => new
                    {
                        s.Id,
                        s.Name,
                        s.RollNumber,
                        s.RegistrationNumber,
                        s.Phone,
                        s.Status,
                        s.StudentPic,
                        s.LastPaidDate,
                        ClassName = _context.Class
                            .Where(c => c.AcID == s.ClassID)
                            .Select(c => c.AcName)
                            .FirstOrDefault(),
                        SectionName = _context.Section
                            .Where(sec => sec.s_Id == s.SectionID)
                            .Select(sec => sec.s_Name)
                            .FirstOrDefault()
                    })
                    .Take(20)
                    .ToListAsync();

                var result = students.Select(s => new
                {
                    s.Id,
                    s.Name,
                    s.RollNumber,
                    s.RegistrationNumber,
                    s.Phone,
                    s.ClassName,
                    s.SectionName,
                    s.Status,
                    s.StudentPic,
                    feeStatusText = s.LastPaidDate.HasValue ? "Paid" : "Pending",
                    feeStatusBadge = s.LastPaidDate.HasValue ? "success" : "warning"
                });

                return Json(new
                {
                    success = true,
                    students = result
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Search Students Error");
                return Json(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        //====================================================
        // ADD STUDENT GET
        //====================================================

        [HttpGet]
        public async Task<IActionResult> AddStudent()
        {
            try
            {
                var model = new AddStudentModel();

                model.RegistrationNumber = await GenerateRegistrationNumberAsync();
                model.RollNumber = await GenerateRollNumberAsync();
                model.Barcode = await GenerateUniqueBarcodeAsync();
                model.LastPaidDate = null;
                model.CreatedDate = DateTime.Now;

                LoadClassDropdown();
                LoadSectionDropdown();

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "AddStudent GET Error");

                // ✅ Fallback model
                var model = new AddStudentModel
                {
                    RegistrationNumber = "REG-CL0-001",
                    RollNumber = "ROLL-CL0-001",
                    Barcode = "STU" + DateTime.Now.ToString("yyMMdd") + "0001",
                    LastPaidDate = null,
                    CreatedDate = DateTime.Now
                };

                LoadClassDropdown();
                LoadSectionDropdown();
                return View(model);
            }
        }

        //====================================================
        // ADD STUDENT POST
        //====================================================

        [HttpPost]
        public async Task<IActionResult> AddStudent(
            AddStudentModel model,
            IFormFile? StudentPicFile)
        {
            try
            {
                ModelState.Remove("StudentPicFile");

                if (!ModelState.IsValid)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Invalid student data"
                    });
                }

                // BARCODE CHECK
                if (string.IsNullOrEmpty(model.Barcode))
                {
                    model.Barcode = await GenerateUniqueBarcodeAsync();
                }
                else
                {
                    bool exist = await _context.Students
                        .AnyAsync(x => x.Barcode == model.Barcode);

                    if (exist)
                    {
                        model.Barcode = await GenerateUniqueBarcodeAsync();
                    }
                }

                // STUDENT IMAGE UPLOAD
                if (StudentPicFile != null && StudentPicFile.Length > 0)
                {
                    if (StudentPicFile.Length > 2 * 1024 * 1024)
                    {
                        return Json(new
                        {
                            success = false,
                            message = "Image size must be less than 2MB"
                        });
                    }

                    string folder = Path.Combine(
                        _environment.WebRootPath,
                        "uploads",
                        "students"
                    );

                    if (!Directory.Exists(folder))
                    {
                        Directory.CreateDirectory(folder);
                    }

                    string fileName = Guid.NewGuid().ToString() +
                        Path.GetExtension(StudentPicFile.FileName);

                    string path = Path.Combine(folder, fileName);

                    using (FileStream fs = new FileStream(path, FileMode.Create))
                    {
                        await StudentPicFile.CopyToAsync(fs);
                    }

                    model.StudentPic = "/uploads/students/" + fileName;
                }

                model.LastPaidDate = null;
                model.CreatedDate = DateTime.Now;

                _context.Students.Add(model);
                await _context.SaveChangesAsync();

                return Json(new
                {
                    success = true,
                    message = "Student added successfully",
                    nextRegistrationNumber = await GenerateRegistrationNumberAsync(),
                    nextRollNumber = await GenerateRollNumberAsync(),
                    barcode = model.Barcode,
                    studentPic = model.StudentPic
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Student Save Error");
                return Json(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        //====================================================
        // EDIT STUDENT GET
        //====================================================

        [HttpGet]
        public async Task<IActionResult> EditStudent(int id)
        {
            var student = await _context.Students
                .FirstOrDefaultAsync(x => x.Id == id);

            if (student == null)
            {
                return NotFound();
            }

            LoadClassDropdown();
            LoadSectionDropdown();

            return View(student);
        }

        //====================================================
        // EDIT STUDENT POST
        //====================================================

        [HttpPost]
        public async Task<IActionResult> EditStudent(
            AddStudentModel model,
            IFormFile? StudentPicFile)
        {
            try
            {
                ModelState.Remove("StudentPicFile");

                if (!ModelState.IsValid)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Invalid data"
                    });
                }

                var oldStudent = await _context.Students
                    .FirstOrDefaultAsync(x => x.Id == model.Id);

                if (oldStudent == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Student not found"
                    });
                }

                // IMAGE UPDATE
                if (StudentPicFile != null && StudentPicFile.Length > 0)
                {
                    if (StudentPicFile.Length > 2 * 1024 * 1024)
                    {
                        return Json(new
                        {
                            success = false,
                            message = "Image size must be less than 2MB"
                        });
                    }

                    if (!string.IsNullOrEmpty(oldStudent.StudentPic))
                    {
                        string oldPath = Path.Combine(
                            _environment.WebRootPath,
                            oldStudent.StudentPic.TrimStart('/')
                        );

                        if (System.IO.File.Exists(oldPath))
                        {
                            System.IO.File.Delete(oldPath);
                        }
                    }

                    string folder = Path.Combine(
                        _environment.WebRootPath,
                        "uploads",
                        "students"
                    );

                    if (!Directory.Exists(folder))
                    {
                        Directory.CreateDirectory(folder);
                    }

                    string fileName = Guid.NewGuid().ToString() +
                        Path.GetExtension(StudentPicFile.FileName);

                    string newPath = Path.Combine(folder, fileName);

                    using (FileStream fs = new FileStream(newPath, FileMode.Create))
                    {
                        await StudentPicFile.CopyToAsync(fs);
                    }

                    model.StudentPic = "/uploads/students/" + fileName;
                }
                else
                {
                    model.StudentPic = oldStudent.StudentPic;
                }

                // KEEP OLD VALUES
                model.Barcode = oldStudent.Barcode;
                model.CreatedDate = oldStudent.CreatedDate;
                model.RollNumber = oldStudent.RollNumber;
                model.RegistrationNumber = oldStudent.RegistrationNumber;
                model.LastPaidDate = oldStudent.LastPaidDate;

                _context.Entry(oldStudent).CurrentValues.SetValues(model);
                await _context.SaveChangesAsync();

                return Json(new
                {
                    success = true,
                    message = "Student updated successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Edit Student Error");
                return Json(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        //====================================================
        // DELETE STUDENT
        //====================================================

        [HttpPost]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            try
            {
                var student = await _context.Students
                    .FirstOrDefaultAsync(x => x.Id == id);

                if (student == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Student not found"
                    });
                }

                if (!string.IsNullOrEmpty(student.StudentPic))
                {
                    string imagePath = Path.Combine(
                        _environment.WebRootPath,
                        student.StudentPic.TrimStart('/')
                    );

                    if (System.IO.File.Exists(imagePath))
                    {
                        System.IO.File.Delete(imagePath);
                    }
                }

                _context.Students.Remove(student);
                await _context.SaveChangesAsync();

                return Json(new
                {
                    success = true,
                    message = "Student deleted successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Delete Student Error");
                return Json(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        //====================================================
        // 🆕 PROCESS PAYMENT
        //====================================================

        [HttpPost]
        public async Task<IActionResult> ProcessPayment(
            int studentId,
            decimal amount,
            string paymentMethod,
            DateTime? paymentDate = null,
            string? bankName = null,
            string? chequeNo = null,
            string? transactionId = null,
            string? remarks = null)
        {
            try
            {
                var student = await _context.Students
                    .FirstOrDefaultAsync(x => x.Id == studentId);

                if (student == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Student not found"
                    });
                }

                if (student.Status?.ToLower() != "active")
                {
                    return Json(new
                    {
                        success = false,
                        message = "Student is not active"
                    });
                }

                DateTime actualPaymentDate = paymentDate ?? DateTime.Now;

                // UPDATE LAST PAID DATE
                student.LastPaidDate = actualPaymentDate;

                // ✅ FIX: PaymentTransactionModel -> PaymentTransaction
                var payment = new PaymentTransactionModel
                {
                    StudentId = studentId,
                    Amount = amount,
                    PaymentDate = actualPaymentDate,
                    PaymentMethod = paymentMethod,
                    BankName = bankName,
                    ChequeNo = chequeNo,
                    TransactionId = transactionId,
                    ReceiptNo = GenerateReceiptNumber(),
                    Status = "Success",
                    CreatedDate = DateTime.Now,
                    Month = actualPaymentDate.ToString("yyyy-MM"),
                    Remarks = remarks
                };

                _context.PaymentTransactions.Add(payment);
                await _context.SaveChangesAsync();

                // Calculate remaining pending
                var feeSettings = await _context.FeeSettings
                    .FirstOrDefaultAsync(f => f.ClassID == student.ClassID && f.IsActive);

                decimal monthlyFee = feeSettings?.MonthlyFee ?? 0;
                DateTime today = DateTime.Now;

                int pendingMonths = 0;
                DateTime startDate = student.LastPaidDate.Value.AddMonths(1);
                DateTime start = new DateTime(startDate.Year, startDate.Month, 1);
                DateTime end = new DateTime(today.Year, today.Month, 1);

                if (start <= end)
                {
                    pendingMonths = ((end.Year - start.Year) * 12) + (end.Month - start.Month);
                    if (startDate.Day > 1 && startDate.Month == today.Month && startDate.Year == today.Year)
                    {
                        pendingMonths += 1;
                    }
                    pendingMonths = pendingMonths > 0 ? pendingMonths : 0;
                }

                decimal totalPending = pendingMonths * monthlyFee;

                return Json(new
                {
                    success = true,
                    message = "Payment processed successfully",
                    receiptNo = payment.ReceiptNo,
                    studentName = student.Name,
                    lastPaidDate = student.LastPaidDate?.ToString("dd-MM-yyyy"),
                    lastPaidMonth = student.LastPaidDate?.ToString("MMMM yyyy"),
                    remainingPendingMonths = pendingMonths,
                    remainingPendingAmount = totalPending,
                    amountPaid = amount
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Process Payment Error");
                return Json(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        //====================================================
        // 🆕 GET DEFAULTER LIST
        //====================================================

        [HttpGet]
        public async Task<IActionResult> GetDefaulterList(string? classFilter = null, int? minDays = null)
        {
            try
            {
                var feeSettings = await _context.FeeSettings
                    .Where(f => f.IsActive)
                    .ToDictionaryAsync(f => f.ClassID, f => f.MonthlyFee);

                var query = _context.Students
                    .AsNoTracking()
                    .Where(s => s.Status == "Active");

                // Class filter
                if (!string.IsNullOrEmpty(classFilter))
                {
                    var classIds = await _context.Class
                        .Where(c => c.AcName == classFilter)
                        .Select(c => c.AcID)
                        .ToListAsync();

                    query = query.Where(s => classIds.Contains(s.ClassID));
                }

                var students = await query
                    .Select(s => new
                    {
                        s.Id,
                        s.Name,
                        s.Phone,
                        s.RollNumber,
                        s.RegistrationNumber,
                        s.Status,
                        s.StudentPic,
                        s.LastPaidDate,
                        s.ClassID,
                        s.SectionID,
                        s.AdmissionDate,

                        ClassName = _context.Class
                            .Where(c => c.AcID == s.ClassID)
                            .Select(c => c.AcName)
                            .FirstOrDefault(),

                        SectionName = _context.Section
                            .Where(sec => sec.s_Id == s.SectionID)
                            .Select(sec => sec.s_Name)
                            .FirstOrDefault()
                    })
                    .OrderByDescending(x => x.Id)
                    .ToListAsync();

                var defaulters = new List<object>();

                foreach (var student in students)
                {
                    decimal monthlyFee = feeSettings.ContainsKey(student.ClassID)
                        ? feeSettings[student.ClassID]
                        : 0;

                    if (student.AdmissionDate.HasValue)
                    {
                        DateTime startDate;

                        if (student.LastPaidDate.HasValue)
                        {
                            startDate = student.LastPaidDate.Value.AddMonths(1);
                        }
                        else
                        {
                            startDate = student.AdmissionDate.Value;
                        }

                        DateTime today = DateTime.Now;
                        DateTime start = new DateTime(startDate.Year, startDate.Month, 1);
                        DateTime end = new DateTime(today.Year, today.Month, 1);

                        if (start <= end)
                        {
                            int months = ((end.Year - start.Year) * 12) + (end.Month - start.Month);

                            if (startDate.Day > 1 && startDate.Month == today.Month && startDate.Year == today.Year)
                            {
                                months += 1;
                            }

                            int pendingMonths = months > 0 ? months : 0;

                            if (pendingMonths > 0)
                            {
                                // Filter by min days if provided
                                if (minDays.HasValue)
                                {
                                    var feeSetting = await _context.FeeSettings
                                        .FirstOrDefaultAsync(f => f.ClassID == student.ClassID && f.IsActive);

                                    int dueDay = feeSetting?.DueDay ?? 10;
                                    DateTime dueDate = new DateTime(today.Year, today.Month, dueDay);
                                    int daysOverdue = (today - dueDate).Days;

                                    if (daysOverdue < minDays.Value)
                                        continue;
                                }

                                defaulters.Add(new
                                {
                                    student.Id,
                                    student.Name,
                                    student.Phone,
                                    student.RollNumber,
                                    student.RegistrationNumber,
                                    student.ClassName,
                                    student.SectionName,
                                    LastPaidDate = student.LastPaidDate?.ToString("dd-MM-yyyy") ?? "Never",
                                    LastPaidMonth = student.LastPaidDate?.ToString("MMMM yyyy") ?? "Never Paid",
                                    MonthlyFee = monthlyFee,
                                    PendingMonths = pendingMonths,
                                    TotalPending = pendingMonths * monthlyFee
                                });
                            }
                        }
                    }
                }

                // Sort by pending months (highest first)
                defaulters = defaulters
                    .OrderByDescending(x => ((dynamic)x).PendingMonths)
                    .ToList();

                return Json(new
                {
                    success = true,
                    totalDefaulters = defaulters.Count,
                    totalPendingAmount = defaulters.Sum(x => ((dynamic)x).TotalPending),
                    defaulters = defaulters
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Get Defaulter List Error");
                return Json(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        //====================================================
        // 🆕 GET STUDENT FEE STATUS (AJAX)
        //====================================================

        [HttpGet]
        public async Task<IActionResult> GetStudentFeeStatus(int studentId)
        {
            try
            {
                var student = await _context.Students
                    .FirstOrDefaultAsync(x => x.Id == studentId);

                if (student == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "Student not found"
                    });
                }

                var feeSettings = await _context.FeeSettings
                    .FirstOrDefaultAsync(f => f.ClassID == student.ClassID && f.IsActive);

                decimal monthlyFee = feeSettings?.MonthlyFee ?? 0;
                int dueDay = feeSettings?.DueDay ?? 10;
                decimal lateFeePerDay = feeSettings?.LateFeePerDay ?? 50;
                decimal maxLateFee = feeSettings?.MaxLateFee ?? 1000;

                DateTime today = DateTime.Now;

                // Pending months
                int pendingMonths = 0;
                DateTime startDate;

                if (student.LastPaidDate.HasValue)
                {
                    startDate = student.LastPaidDate.Value.AddMonths(1);
                }
                else
                {
                    startDate = student.AdmissionDate ?? DateTime.Now;
                }

                DateTime start = new DateTime(startDate.Year, startDate.Month, 1);
                DateTime end = new DateTime(today.Year, today.Month, 1);

                if (start <= end)
                {
                    pendingMonths = ((end.Year - start.Year) * 12) + (end.Month - start.Month);

                    if (startDate.Day > 1 && startDate.Month == today.Month && startDate.Year == today.Year)
                    {
                        pendingMonths += 1;
                    }

                    pendingMonths = pendingMonths > 0 ? pendingMonths : 0;
                }

                decimal totalPending = pendingMonths * monthlyFee;

                // Late fee
                decimal lateFee = 0;
                bool isOverdue = false;
                int daysOverdue = 0;

                if (student.LastPaidDate.HasValue)
                {
                    DateTime lastPaidMonthStart = new DateTime(
                        student.LastPaidDate.Value.Year,
                        student.LastPaidDate.Value.Month,
                        1
                    );

                    if (lastPaidMonthStart < new DateTime(today.Year, today.Month, 1))
                    {
                        isOverdue = true;
                        DateTime dueDate = new DateTime(today.Year, today.Month, dueDay);
                        daysOverdue = (today - dueDate).Days;

                        if (daysOverdue > 0)
                        {
                            lateFee = Math.Min(daysOverdue * lateFeePerDay, maxLateFee);
                        }
                    }
                }

                // Payment history (last 10)
                var paymentHistory = await _context.PaymentTransactions
                    .Where(p => p.StudentId == studentId)
                    .OrderByDescending(p => p.PaymentDate)
                    .Select(p => new
                    {
                        p.Amount,
                        PaymentDate = p.PaymentDate.ToString("dd-MM-yyyy"),
                        p.PaymentMethod,
                        p.ReceiptNo,
                        p.Status
                    })
                    .Take(10)
                    .ToListAsync();

                return Json(new
                {
                    success = true,
                    student = new
                    {
                        student.Id,
                        student.Name,
                        student.Phone,
                        student.ClassID,
                        student.SectionID,
                        student.RollNumber,
                        student.RegistrationNumber,
                        student.Status,
                        ClassName = _context.Class
                            .Where(c => c.AcID == student.ClassID)
                            .Select(c => c.AcName)
                            .FirstOrDefault(),
                        SectionName = _context.Section
                            .Where(sec => sec.s_Id == student.SectionID)
                            .Select(sec => sec.s_Name)
                            .FirstOrDefault()
                    },
                    feeStatus = new
                    {
                        monthlyFee = monthlyFee,
                        pendingMonths = pendingMonths,
                        totalPending = totalPending,
                        lateFee = lateFee,
                        netPayable = totalPending + lateFee,
                        isOverdue = isOverdue,
                        daysOverdue = daysOverdue > 0 ? daysOverdue : 0,
                        lastPaidDate = student.LastPaidDate?.ToString("dd-MM-yyyy"),
                        lastPaidMonth = student.LastPaidDate?.ToString("MMMM yyyy") ?? "Never Paid",
                        dueDate = new DateTime(today.Year, today.Month, dueDay).ToString("dd-MM-yyyy"),
                        nextDueDate = new DateTime(today.Year, today.Month, dueDay).AddMonths(1).ToString("dd-MM-yyyy")
                    },
                    paymentHistory = paymentHistory
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Get Student Fee Status Error");
                return Json(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        //====================================================
        // 🆕 FEE SETTINGS - GET
        //====================================================

        [HttpGet]
        public async Task<IActionResult> FeeSettings(int? id)
        {
            FeeSettingsModel model = new FeeSettingsModel();

            if (id.HasValue && id.Value > 0)
            {
                model = await _context.FeeSettings
                    .FirstOrDefaultAsync(f => f.Id == id.Value);

                if (model == null)
                {
                    return NotFound();
                }
            }
            else
            {
                model.CreatedDate = DateTime.Now;
                model.IsActive = true;
                model.LateFeePerDay = 50;
                model.MaxLateFee = 1000;
                model.DueDay = 10;
            }

            LoadClassDropdown();
            return View(model);
        }

        //====================================================
        // 🆕 FEE SETTINGS - POST
        //====================================================

        [HttpPost]
        public async Task<IActionResult> FeeSettings(FeeSettingsModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    LoadClassDropdown();
                    return View(model);
                }

                // Agar Active hai toh purani setting ko inactive karo
                if (model.IsActive)
                {
                    var existingActive = await _context.FeeSettings
                        .FirstOrDefaultAsync(f => f.ClassID == model.ClassID && f.IsActive && f.Id != model.Id);

                    if (existingActive != null)
                    {
                        existingActive.IsActive = false;
                        existingActive.UpdatedDate = DateTime.Now;
                    }
                }

                if (model.Id == 0)
                {
                    model.CreatedDate = DateTime.Now;
                    _context.FeeSettings.Add(model);
                }
                else
                {
                    var existing = await _context.FeeSettings.FindAsync(model.Id);
                    if (existing == null)
                    {
                        return NotFound();
                    }

                    existing.ClassID = model.ClassID;
                    existing.MonthlyFee = model.MonthlyFee;
                    existing.AnnualFee = model.AnnualFee;
                    existing.BusFee = model.BusFee;
                    existing.LateFeePerDay = model.LateFeePerDay;
                    existing.MaxLateFee = model.MaxLateFee;
                    existing.DueDay = model.DueDay;
                    existing.GracePeriodDays = model.GracePeriodDays;
                    existing.EffectiveFrom = model.EffectiveFrom;
                    existing.EffectiveTo = model.EffectiveTo;
                    existing.IsActive = model.IsActive;
                    existing.UpdatedDate = DateTime.Now;
                }

                await _context.SaveChangesAsync();

                TempData["Success"] = "Fee settings saved successfully!";
                return RedirectToAction("FeeSettingsList");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Save Fee Settings Error");
                ModelState.AddModelError("", ex.Message);
                LoadClassDropdown();
                return View(model);
            }
        }

        //====================================================
        // 🆕 FEE SETTINGS LIST
        //====================================================

        [HttpGet]
        public async Task<IActionResult> FeeSettingsList()
        {
            var settings = await _context.FeeSettings
                .OrderByDescending(f => f.IsActive)
                .ThenBy(f => f.ClassID)
                .ToListAsync();

            // Get class names
            var classNames = await _context.Class
                .ToDictionaryAsync(c => c.AcID, c => c.AcName);

            ViewBag.ClassNames = classNames;
            LoadClassDropdown();

            return View(settings);
        }

        //====================================================
        // 🆕 FEE SETTINGS - DELETE
        //====================================================

        [HttpPost]
        public async Task<IActionResult> DeleteFeeSetting(int id)
        {
            try
            {
                var setting = await _context.FeeSettings.FindAsync(id);
                if (setting == null)
                {
                    return Json(new { success = false, message = "Setting not found" });
                }

                _context.FeeSettings.Remove(setting);
                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Setting deleted successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Delete Fee Setting Error");
                return Json(new { success = false, message = ex.Message });
            }
        }

        //====================================================
        // 🆕 GET FEE SETTINGS BY CLASS (AJAX)
        //====================================================

        [HttpGet]
        public async Task<IActionResult> GetFeeSettingsByClass(int classId)
        {
            try
            {
                var settings = await _context.FeeSettings
                    .Where(f => f.ClassID == classId && f.IsActive)
                    .FirstOrDefaultAsync();

                if (settings == null)
                {
                    return Json(new
                    {
                        success = false,
                        message = "No active fee settings found for this class"
                    });
                }

                return Json(new
                {
                    success = true,
                    settings = new
                    {
                        settings.MonthlyFee,
                        settings.AnnualFee,
                        settings.BusFee,
                        settings.LateFeePerDay,
                        settings.MaxLateFee,
                        settings.DueDay,
                        settings.GracePeriodDays
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Get Fee Settings By Class Error");
                return Json(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        //====================================================
        // GENERATE REGISTRATION NUMBER (Safe)
        //====================================================

        private async Task<string> GenerateRegistrationNumberAsync()
        {
            try
            {
                if (_context == null || _context.Students == null)
                {
                    _logger?.LogWarning("Context or Students DbSet is null");
                    return "REG-CL0-001";
                }

                var hasStudents = await _context.Students.AnyAsync();
                if (!hasStudents)
                {
                    return "REG-CL0-001";
                }

                var last = await _context.Students
                    .OrderByDescending(x => x.Id)
                    .Select(x => x.RegistrationNumber)
                    .FirstOrDefaultAsync();

                if (string.IsNullOrEmpty(last))
                {
                    return "REG-CL0-001";
                }

                // ✅ MANUAL NUMBER EXTRACT (Without Regex)
                int lastDashIndex = last.LastIndexOf('-');
                if (lastDashIndex >= 0 && lastDashIndex < last.Length - 1)
                {
                    string numberPart = last.Substring(lastDashIndex + 1);
                    if (int.TryParse(numberPart, out int number))
                    {
                        int newNumber = number + 1;
                        return "REG-CL0-" + newNumber.ToString("D3");
                    }
                }

                return "REG-CL0-001";
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "GenerateRegistrationNumberAsync Error");
                return "REG-CL0-001";
            }
        }
        //====================================================
        // GENERATE ROLL NUMBER (Safe)
        //====================================================

        private async Task<string> GenerateRollNumberAsync()
        {
            try
            {
                if (_context == null || _context.Students == null)
                {
                    _logger?.LogWarning("Context or Students DbSet is null");
                    return "ROLL-CL0-001";
                }

                var hasStudents = await _context.Students.AnyAsync();
                if (!hasStudents)
                {
                    return "ROLL-CL0-001";
                }

                var last = await _context.Students
                    .OrderByDescending(x => x.Id)
                    .Select(x => x.RollNumber)
                    .FirstOrDefaultAsync();

                if (string.IsNullOrEmpty(last))
                {
                    return "ROLL-CL0-001";
                }

                var match = Regex.Match(last, @"\d+$");

                if (match.Success)
                {
                    int number = int.Parse(match.Value);
                    int newNumber = number + 1;
                    return "ROLL-CL0-" + newNumber.ToString("D3");
                }

                return "ROLL-CL0-001";
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "GenerateRollNumberAsync Error");
                return "ROLL-CL0-001";
            }
        }

        //====================================================
        // GENERATE UNIQUE BARCODE (Safe)
        //====================================================

        private async Task<string> GenerateUniqueBarcodeAsync()
        {
            try
            {
                if (_context == null || _context.Students == null)
                {
                    _logger?.LogWarning("Context or Students DbSet is null");
                    return "STU" + DateTime.Now.ToString("yyMMdd") + "0001";
                }

                string barcode;
                int attempts = 0;
                int maxAttempts = 100;

                do
                {
                    string date = DateTime.Now.ToString("yyMMdd");
                    string random = new Random().Next(1000, 9999).ToString();
                    barcode = "STU" + date + random;
                    attempts++;

                    if (attempts > maxAttempts)
                    {
                        string timestamp = DateTime.Now.Ticks.ToString().Substring(10, 4);
                        barcode = "STU" + DateTime.Now.ToString("yyMMdd") + timestamp;
                        break;
                    }
                }
                while (await _context.Students.AnyAsync(x => x.Barcode == barcode));

                return barcode;
            }
            catch (Exception ex)
            {
                _logger?.LogError(ex, "GenerateUniqueBarcodeAsync Error");
                return "STU" + DateTime.Now.ToString("yyMMdd") + new Random().Next(1000, 9999).ToString();
            }
        }

        //====================================================
        // GENERATE RECEIPT NUMBER
        //====================================================

        private string GenerateReceiptNumber()
        {
            string date = DateTime.Now.ToString("yyyyMMdd");
            string random = new Random().Next(1000, 9999).ToString();
            return "RCP-" + date + "-" + random;
        }

        //====================================================
        // LOAD CLASS DROPDOWN
        //====================================================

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

        //====================================================
        // LOAD SECTION DROPDOWN
        //====================================================

        private void LoadSectionDropdown()
        {
            ViewBag.SectionList = _context.Section
                .Select(s => new SelectListItem
                {
                    Value = s.s_Id.ToString(),
                    Text = s.s_Name
                })
                .ToList();
        }
    }
}