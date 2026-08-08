using DashboardDesign.Data;
using DashboardDesign.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DashboardDesign.Controllers
{
    public class FeeStructureController : Controller
    {
        private readonly AddStudentDbContext _context;

        public FeeStructureController(AddStudentDbContext context)
        {
            _context = context;
        }

        //====================================================
        // FEE STRUCTURE MANAGE PAGE
        //====================================================

        [HttpGet]
        public async Task<IActionResult> Index(int? id)
        {
            await LoadClass();
            var feeList = await _context.FeeStructures
                .OrderByDescending(x => x.FeeStructureID)
                .ToListAsync();
            var classIds = feeList.Select(x => x.ClassID).Distinct().ToList();
            var classDict = await _context.Class
                .Where(x => classIds.Contains(x.AcID))
                .ToDictionaryAsync(x => x.AcID, x => x.AcName);
            foreach (var item in feeList)
            {
                item.ClassName = classDict.ContainsKey(item.ClassID) ? classDict[item.ClassID] : "N/A";
            }
            ViewBag.FeeList = feeList;
            if (id == null || id == 0)
            {
                return View("Index", new FeeStructureModel
                {
                    Status = true,
                    SessionYear = DateTime.Now.Year + "-" + (DateTime.Now.Year + 1)
                });
            }
            var fee = await _context.FeeStructures
                .FirstOrDefaultAsync(x => x.FeeStructureID == id);
            if (fee == null)
                return NotFound();
            return View("Index", fee);
        }

        //====================================================
        // SAVE / UPDATE FEE STRUCTURE (POST)
        //====================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(FeeStructureModel model)
        {
            try
            {
                ModelState.Clear();

                if (model.FeeStructureID == 0)
                {
                    model.CreatedDate = DateTime.Now;
                    _context.FeeStructures.Add(model);
                    TempData["Success"] = "Fee Structure Added Successfully!";
                }
                else
                {
                    _context.FeeStructures.Update(model);
                    TempData["Success"] = "Fee Structure Updated Successfully!";
                }

                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                await LoadClass();
                ViewBag.FeeList = await _context.FeeStructures
                    .OrderByDescending(x => x.FeeStructureID)
                    .ToListAsync();
                return View("Index", model);
            }
        }

        //====================================================
        // DELETE FEE STRUCTURE
        //====================================================

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var fee = await _context.FeeStructures
                .FirstOrDefaultAsync(x => x.FeeStructureID == id);

            if (fee != null)
            {
                _context.FeeStructures.Remove(fee);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Fee Structure Deleted Successfully";
            }

            return RedirectToAction("Index");
        }

        //====================================================
        // FEE COLLECTION PAGE
        //====================================================

        [HttpGet]
        public async Task<ActionResult> Collection()
        {
            try
            {
                // Check if _context or Class is null
                if (_context == null || _context.Class == null)
                {
                    ViewBag.ClassList = new List<SelectListItem>();
                    ViewBag.Error = "Class data not available";
                    return View();
                }

                ViewBag.ClassList = await _context.Class
                    .AsNoTracking()
                    .Select(c => new SelectListItem
                    {
                        Value = c.AcID == null ? "" : c.AcID.ToString(),
                        Text = c.AcName ?? "N/A"
                    })
                    .OrderBy(c => c.Text)
                    .ToListAsync();

                ViewBag.Error = null; // ✅ Clear error on success
            }
            catch (Exception ex)
            {
                // Log the actual error
                Console.WriteLine($"Collection Error: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");

                // ✅ Set error in catch block
                ViewBag.ClassList = new List<SelectListItem>();
                ViewBag.Error = "Unable to load classes: " + ex.Message;
            }

            return View(); // ✅ EK BAAR RETURN
        }

        //====================================================
        // GET FEE NAMES BY CLASS (AJAX)
        //====================================================

        [HttpGet]
        public async Task<IActionResult> GetFeeNamesByClass(int classId)
        {
            try
            {
                var fees = await _context.FeeStructures
                    .Where(x => x.ClassID == classId && x.Status == true)
                    .Select(x => new
                    {
                        feeStructureID = x.FeeStructureID,
                        feeName = x.FeeName
                    })
                    .OrderBy(x => x.feeName)
                    .ToListAsync();

                return Json(fees);
            }
            catch (Exception ex)
            {
                return Json(new List<object>());
            }
        }

        //====================================================
        // GET FEE DETAILS (AJAX)
        //====================================================

        [HttpGet]
        public async Task<IActionResult> GetFeeDetails(int feeId)
        {
            try
            {
                var fee = await _context.FeeStructures
                    .Where(x => x.FeeStructureID == feeId)
                    .Select(x => new
                    {
                        x.FeeName,
                        x.Amount,
                        x.FeeType,
                        x.SessionYear,
                        x.DueDay,
                        x.Status
                    })
                    .FirstOrDefaultAsync();

                return Json(fee);
            }
            catch (Exception ex)
            {
                return Json(new { });
            }
        }

        //====================================================
        // GET STUDENTS BY CLASS (AJAX)
        //====================================================

        [HttpGet]
        public async Task<IActionResult> GetStudentsByClass(int classId)
        {
            try
            {
                var students = await _context.Students
                    .Where(x => x.ClassID == classId && x.Status == "Active")
                    .Select(s => new
                    {
                        id = s.Id,
                        name = s.Name,
                        regNo = s.RegistrationNumber
                    })
                    .OrderBy(x => x.name)
                    .ToListAsync();

                return Json(students);
            }
            catch (Exception ex)
            {
                return Json(new List<object>());
            }
        }

        //====================================================
        // GET STUDENT DETAILS (AJAX)
        //====================================================
        //====================================================
        // GET STUDENT DETAILS (AJAX) - FIXED
        //====================================================

        //====================================================
        // GET STUDENT DETAILS (AJAX) - FIXED
        //====================================================
        [HttpGet]
        public async Task<IActionResult> GetStudentDetails(int studentId)
        {
            try
            {
                var student = await _context.Students
                    .Where(x => x.Id == studentId)
                    .Select(s => new
                    {
                        s.Id,
                        s.Name,
                        s.FatherName,
                        s.Phone,
                        s.RollNumber,
                        RegistrationNumber = s.RegistrationNumber,
                        StudentPic = s.StudentPic,
                        Status = s.Status,
                        // ✅ Directly get class and section names using navigation properties
                        ClassName = _context.Class
                            .Where(c => c.AcID == s.ClassID)
                            .Select(c => c.AcName)
                            .FirstOrDefault() ?? "N/A",
                        SectionName = _context.Section
                            .Where(sec => sec.s_Id == s.SectionID)
                            .Select(sec => sec.s_Name)
                            .FirstOrDefault() ?? "N/A"
                    })
                    .FirstOrDefaultAsync();

                if (student == null)
                    return Json(new { success = false, message = "Student not found!" });

                return Json(new { success = true, student = student });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }
        //====================================================
        // GET STUDENT INVOICES (AJAX) - UPDATED
        //====================================================

        [HttpGet]
        public async Task<IActionResult> StudentInvoice(int studentId)
        {
            try
            {
                var invoices = await _context.FeeInvoices
                    .Where(x => x.StudentID == studentId)
                    .OrderByDescending(x => x.Year)
                    .ThenByDescending(x => x.Month)
                    .Select(x => new
                    {
                        invoiceID = x.InvoiceID,
                        month = GetMonthName(x.Month),  // Convert int to month name
                        year = x.Year,
                        feeName = x.FeeName ?? "Unknown",  // Include fee name
                        totalAmount = x.TotalAmount,
                        discount = x.DiscountAmount,
                        fine = x.FineAmount,
                        netAmount = x.NetAmount,
                        paid = x.PaidAmount,
                        remaining = x.RemainingAmount,
                        status = x.Status,
                        dueDate = x.DueDate
                    })
                    .ToListAsync();

                return Json(invoices);
            }
            catch (Exception ex)
            {
                return Json(new List<object>());
            }
        }

        //====================================================
        // SAVE PAYMENT (POST) - KEEP EXISTING
        //====================================================

        [HttpPost]
        public async Task<IActionResult> SavePayment(
            int invoiceID,
            decimal amountPaid,
            string paymentMethod,
            string receiptNo,
            string remarks)
        {
            try
            {
                // ✅ Validation
                if (amountPaid <= 0)
                {
                    return Json(new { success = false, message = "Amount must be greater than zero!" });
                }

                if (string.IsNullOrWhiteSpace(receiptNo))
                {
                    return Json(new { success = false, message = "Receipt number is required!" });
                }

                // ✅ Check if invoice exists
                var invoice = await _context.FeeInvoices
                    .FirstOrDefaultAsync(x => x.InvoiceID == invoiceID);

                if (invoice == null)
                {
                    return Json(new { success = false, message = "Invoice not found!" });
                }

                if (invoice.Status == "Paid")
                {
                    return Json(new { success = false, message = "Invoice already paid!" });
                }

                if (amountPaid > invoice.RemainingAmount)
                {
                    return Json(new
                    {
                        success = false,
                        message = $"Amount cannot exceed remaining balance: ₹{invoice.RemainingAmount:N2}"
                    });
                }

                // ✅ Check if receipt already exists
                var existingReceipt = await _context.FeePayments
                    .FirstOrDefaultAsync(x => x.ReceiptNo == receiptNo);

                if (existingReceipt != null)
                {
                    return Json(new { success = false, message = "Receipt number already exists! Please use a different number." });
                }

                // ✅ Begin Transaction
                using (var transaction = await _context.Database.BeginTransactionAsync())
                {
                    try
                    {
                        // 1. Create payment
                        var payment = new FeePaymentModel
                        {
                            InvoiceID = invoiceID,
                            AmountPaid = amountPaid,
                            PaymentDate = DateTime.Now,
                            PaymentMethod = paymentMethod ?? "Cash",
                            ReceiptNo = receiptNo,
                            ReceivedBy = null,
                            Remarks = remarks ?? ""
                        };

                        _context.FeePayments.Add(payment);
                        await _context.SaveChangesAsync();

                        // 2. Update invoice
                        invoice.PaidAmount += amountPaid;
                        invoice.RemainingAmount -= amountPaid;
                        invoice.Status = invoice.RemainingAmount <= 0 ? "Paid" : "Partial";

                        _context.FeeInvoices.Update(invoice);
                        await _context.SaveChangesAsync();

                        await transaction.CommitAsync();

                        return Json(new
                        {
                            success = true,
                            message = "✅ Payment saved successfully!",
                            paymentId = payment.PaymentID,
                            receiptNo = receiptNo
                        });
                    }
                    catch (Exception ex)
                    {
                        await transaction.RollbackAsync();
                        return Json(new { success = false, message = ex.Message });
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        //====================================================
        // ⭐ NEW: COLLECT NEW FEE (Direct submission)
        //====================================================
        //====================================================
        // COLLECT NEW FEE - FIXED
        //====================================================
        [HttpPost]
        public async Task<IActionResult> CollectNewFee([FromBody] NewFeeCollectionModel model)
        {
            try
            {
                // 1. Get student
                var student = await _context.Students
                    .Where(s => s.Id == model.StudentId)
                    .Select(s => new { s.Id, s.ClassID })
                    .FirstOrDefaultAsync();

                if (student == null)
                    return Json(new { success = false, message = "Student not found!" });

                // 2. Get fee structure
                var feeStructure = await _context.FeeStructures
                    .FirstOrDefaultAsync(f => f.ClassID == student.ClassID
                        && f.FeeName == model.FeeName
                        && f.Status == true);

                if (feeStructure == null)
                    return Json(new { success = false, message = "Fee structure not found!" });

                // 3. Check duplicate
                int monthNumber = GetMonthNumber(model.Month);
                var existingInvoice = await _context.FeeInvoices
                    .FirstOrDefaultAsync(i => i.StudentID == model.StudentId
                        && i.Month == monthNumber
                        && i.Year == model.Year
                        && i.FeeName == model.FeeName);

                if (existingInvoice != null)
                    return Json(new { success = false, message = "Invoice already exists!" });

                // ✅ HARDCODED VALUES - TEST
                decimal totalAmount = 1000;  // Hardcoded
                decimal discountAmount = 0;
                decimal fineAmount = 0;
                decimal netAmount = 1000;    // Hardcoded
                decimal paidAmount = 1000;   // Hardcoded
                decimal remainingAmount = 0; // Hardcoded

                string receiptNo = "RCP-" + DateTime.Now.ToString("yyyyMMddHHmmss") +
                    new Random().Next(100, 999).ToString();

                var invoice = new FeeInvoiceModel
                {
                    StudentID = model.StudentId,
                    Month = monthNumber,
                    Year = model.Year,
                    FeeName = model.FeeName ?? "Unknown",
                    TotalAmount = totalAmount,
                    DiscountAmount = discountAmount,
                    FineAmount = fineAmount,
                    NetAmount = netAmount,
                    PaidAmount = paidAmount,
                    RemainingAmount = remainingAmount, // ✅ 0 set ho raha hai
                    Status = remainingAmount == 0 ? "Paid" : (paidAmount > 0 ? "Partial" : "Unpaid"),
                    DueDate = DateTime.Now.AddDays(30),
                    CreatedDate = DateTime.Now
                };

                _context.FeeInvoices.Add(invoice);
                await _context.SaveChangesAsync();

                // 7. Save Payment
                var payment = new FeePaymentModel
                {
                    InvoiceID = invoice.InvoiceID,
                    AmountPaid = paidAmount,
                    PaymentDate = DateTime.Now,
                    PaymentMethod = model.PaymentMethod ?? "Cash",
                    ReceiptNo = receiptNo,
                    ReceivedBy = null,
                    Remarks = model.Remarks ?? ""
                };

                _context.FeePayments.Add(payment);
                await _context.SaveChangesAsync();

                return Json(new
                {
                    success = true,
                    message = "✅ Fee collected successfully!",
                    receiptNo = receiptNo,
                    invoiceId = invoice.InvoiceID
                });
            }
            catch (DbUpdateException ex)
            {
                var innerEx = ex.InnerException?.Message ?? ex.Message;
                return Json(new { success = false, message = "Database Error: " + innerEx });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }
        //====================================================
        // ⭐ NEW: GET FEE AMOUNT (AJAX)
        //====================================================

        [HttpGet]
        public async Task<IActionResult> GetFeeAmount(int classId, string feeName)
        {
            try
            {
                var fee = await _context.FeeStructures
                    .FirstOrDefaultAsync(f => f.ClassID == classId && f.FeeName == feeName && f.Status == true);

                if (fee != null)
                    return Json(new { amount = fee.Amount });

                return Json(new { amount = 0 });
            }
            catch
            {
                return Json(new { amount = 0 });
            }
        }

        //====================================================
        // GET RECEIPT - USING FeeReceiptModel
        //====================================================

        [HttpGet]
        public async Task<IActionResult> Receipt(int paymentId)
        {
            try
            {
                // ✅ Using SQL query directly to fill FeeReceiptModel
                var receipt = await _context.Database
                    .SqlQueryRaw<FeeReceiptModel>(@"
                        SELECT
                            FP.PaymentID,
                            FP.ReceiptNo,
                            FP.PaymentDate,
                            FP.AmountPaid AS PaidAmount,
                            FP.PaymentMethod,
                            FP.Remarks,
                            S.Id AS StudentID,
                            S.Name AS StudentName,
                            S.RegistrationNumber,
                            C.AcName AS ClassName,
                            FI.Month,
                            FI.Year,
                            FI.TotalAmount,
                            FI.DiscountAmount,
                            FI.FineAmount,
                            FI.NetAmount,
                            FI.PaidAmount,
                            FI.RemainingAmount
                        FROM tblFeePayment FP
                        INNER JOIN tblFeeInvoice FI ON FP.InvoiceID = FI.InvoiceID
                        INNER JOIN tblStudents S ON FI.StudentID = S.Id
                        LEFT JOIN tblAddClass C ON S.ClassID = C.AcID
                        WHERE FP.PaymentID = {0}
                    ", paymentId)
                    .FirstOrDefaultAsync();

                if (receipt == null)
                {
                    return NotFound("Payment not found!");
                }

                return View(receipt);
            }
            catch (Exception ex)
            {
                return NotFound(ex.Message);
            }
        }

        //====================================================
        // GET STUDENT FEE BALANCE (AJAX)
        //====================================================

        [HttpGet]
        public async Task<IActionResult> GetStudentBalance(int studentId)
        {
            try
            {
                var invoices = await _context.FeeInvoices
                    .Where(x => x.StudentID == studentId)
                    .ToListAsync();

                var result = new
                {
                    TotalInvoices = invoices.Count,
                    TotalPaid = invoices.Sum(x => x.PaidAmount),
                    PendingCount = invoices.Count(x => x.Status != "Paid"),
                    TotalDue = invoices.Where(x => x.Status != "Paid").Sum(x => x.RemainingAmount)
                };

                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new { TotalInvoices = 0, TotalPaid = 0, PendingCount = 0, TotalDue = 0 });
            }
        }

        //====================================================
        // SEARCH STUDENT (AJAX)
        //====================================================

        [HttpGet]
        public async Task<IActionResult> SearchStudent(string search)
        {
            if (string.IsNullOrWhiteSpace(search))
            {
                return Json(new List<object>());
            }

            var data = await _context.Students
                .Where(x => x.Name.Contains(search) || x.RegistrationNumber.Contains(search))
                .Select(x => new
                {
                    id = x.Id,
                    name = x.Name,
                    regNo = x.RegistrationNumber,
                    classID = x.ClassID
                })
                .Take(20)
                .ToListAsync();

            return Json(data);
        }

        //====================================================
        // GENERATE MONTHLY FEE (POST)
        //====================================================

        [HttpPost]
        public async Task<IActionResult> GenerateFee(int classID, int month, int year)
        {
            try
            {
                var parameters = new[]
                {
                    new SqlParameter("@ClassID", classID),
                    new SqlParameter("@Month", month),
                    new SqlParameter("@Year", year)
                };

                await _context.Database
                    .ExecuteSqlRawAsync("EXEC sp_GenerateMonthlyFee @ClassID, @Month, @Year", parameters);

                TempData["Success"] = "Monthly Fee Generated Successfully";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> GenerateFeeForm()
        {
            await LoadClass();
            return View();
        }

        //====================================================
        // LOAD CLASS DROPDOWN
        //====================================================

        private async Task LoadClass()
        {
            try
            {
                var classData = await _context.Class
                    .Select(x => new SelectListItem
                    {
                        Value = x.AcID == null ? "" : x.AcID.ToString(),  // ✅ Old style
                        Text = x.AcName == null ? "N/A" : x.AcName         // ✅ Old style
                    })
                    .OrderBy(x => x.Text)
                    .ToListAsync();

                ViewBag.ClassList = classData.Any() ? classData : new List<SelectListItem>();
            }
            catch (Exception ex)
            {
                ViewBag.ClassList = new List<SelectListItem>();
                ViewBag.Error = ex.Message;
            }
        }

        //====================================================
        // HELPER METHODS
        //====================================================

        private int GetMonthNumber(string monthName)
        {
            var months = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
            {
                {"January", 1}, {"February", 2}, {"March", 3}, {"April", 4},
                {"May", 5}, {"June", 6}, {"July", 7}, {"August", 8},
                {"September", 9}, {"October", 10}, {"November", 11}, {"December", 12}
            };
            return months.TryGetValue(monthName, out int month) ? month : DateTime.Now.Month;
        }

        private string GetMonthName(int monthNumber)
        {
            var monthNames = new[] {
                "January", "February", "March", "April", "May", "June",
                "July", "August", "September", "October", "November", "December"
            };
            return (monthNumber >= 1 && monthNumber <= 12) ? monthNames[monthNumber - 1] : "Invalid";
        }
    }
}