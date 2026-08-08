using DashboardDesign.Data;
using DashboardDesign.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace DashboardDesign.Controllers
{
    public class DiagnosticController : Controller
    {
        private readonly AddStudentDbContext _context;

        public DiagnosticController(AddStudentDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Check()
        {
            var sb = new StringBuilder();
            sb.AppendLine("========== DATABASE DIAGNOSTIC ==========");
            sb.AppendLine();

            // 1) Connection check
            try
            {
                bool canConnect = await _context.Database.CanConnectAsync();
                sb.AppendLine(canConnect ? "✅ CONNECTION: OK" : "❌ CONNECTION: FAILED");
            }
            catch (Exception ex)
            {
                sb.AppendLine("❌ CONNECTION ERROR: " + ex.Message);
                return Content(sb.ToString());
            }

            sb.AppendLine();
            sb.AppendLine("========== TABLE BY TABLE CHECK ==========");
            sb.AppendLine();

            // 2) Har table ko alag test karo
            await TestTable("Students (tblStudents)", () => _context.Students.Take(1).ToListAsync(), sb);
            await TestTable("Class (tblAddClass)", () => _context.Class.Take(1).ToListAsync(), sb);
            await TestTable("Section (tblSection)", () => _context.Section.Take(1).ToListAsync(), sb);
            await TestTable("Room (tblRoomNo)", () => _context.Room.Take(1).ToListAsync(), sb);
            await TestTable("Teachers (tblTeacher)", () => _context.Teachers.Take(1).ToListAsync(), sb);
            await TestTable("TeacherDetails (tblTeacherDetail)", () => _context.TeacherDetails.Take(1).ToListAsync(), sb);
            await TestTable("SubjectModel (tblAddSubject)", () => _context.SubjectModel.Take(1).ToListAsync(), sb);
            await TestTable("Attendance (tblAttendance)", () => _context.Attendance.Take(1).ToListAsync(), sb);
            await TestTable("FeeStructures (tblFeeStructure)", () => _context.FeeStructures.Take(1).ToListAsync(), sb);
            await TestTable("FeeInvoices (tblFeeInvoice)", () => _context.FeeInvoices.Take(1).ToListAsync(), sb);
            await TestTable("FeePayments (tblFeePayment)", () => _context.FeePayments.Take(1).ToListAsync(), sb);
            await TestTable("FeeSettings (tblFeeSettings)", () => _context.FeeSettings.Take(1).ToListAsync(), sb);
            await TestTable("PaymentTransactions (tblPaymentTransactions)", () => _context.PaymentTransactions.Take(1).ToListAsync(), sb);

            sb.AppendLine();
            sb.AppendLine("========== DONE ==========");

            return Content(sb.ToString());
        }

        private async Task TestTable<T>(string name, Func<Task<List<T>>> query, StringBuilder sb)
        {
            try
            {
                var result = await query();
                sb.AppendLine($"✅ {name} -> OK ({result.Count} row(s) fetched)");
            }
            catch (Exception ex)
            {
                sb.AppendLine($"❌ {name} -> ERROR: {ex.Message}");
            }
        }

        [HttpGet]
        public IActionResult RawConnectionTest()
        {
            var sb = new StringBuilder();
            sb.AppendLine("========== RAW SQL CONNECTION TEST ==========");
            sb.AppendLine();

            string connStr = "Data Source=.;Initial Catalog=dbSchoolManagementSystem;Integrated Security=True;Encrypt=False";

            sb.AppendLine("Using connection string:");
            sb.AppendLine(connStr);
            sb.AppendLine();

            try
            {
                using (var conn = new Microsoft.Data.SqlClient.SqlConnection(connStr))
                {
                    conn.Open();
                    sb.AppendLine("✅ SUCCESS: SQL Server se connection ban gaya!");
                    sb.AppendLine("Server Version: " + conn.ServerVersion);
                    sb.AppendLine("Database: " + conn.Database);
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                sb.AppendLine("❌ FAILED: Connection nahi bana");
                sb.AppendLine("ERROR TYPE: " + ex.GetType().Name);
                sb.AppendLine("ERROR MESSAGE: " + ex.Message);
            }

            return Content(sb.ToString());
        }

        [HttpGet]
        public async Task<IActionResult> DbContextTest()
        {
            var sb = new StringBuilder();
            sb.AppendLine("========== DBCONTEXT (EF CORE) TEST ==========");
            sb.AppendLine();

            try
            {
                sb.AppendLine("Step 1: DbContext object mila? -> " + (_context != null ? "✅ YES" : "❌ NULL"));

                var connStr = _context.Database.GetConnectionString();
                sb.AppendLine("Step 2: Connection String -> " + (connStr ?? "❌ NULL / KHALI"));

                sb.AppendLine("Step 3: CanConnectAsync() try kar rahe hain...");
                bool canConnect = await _context.Database.CanConnectAsync();
                sb.AppendLine(canConnect ? "✅ SUCCESS: DbContext se connection ban gaya!" : "❌ FAILED: CanConnect false return hua");

                if (canConnect)
                {
                    sb.AppendLine();
                    sb.AppendLine("Step 4: Students table se 1 record fetch kar rahe hain...");
                    var count = await _context.Students.CountAsync();
                    sb.AppendLine($"✅ Total Students in DB: {count}");
                }
            }
            catch (Exception ex)
            {
                sb.AppendLine("❌ ERROR TYPE: " + ex.GetType().Name);
                sb.AppendLine("❌ ERROR MESSAGE: " + ex.Message);
                sb.AppendLine("❌ INNER EXCEPTION: " + (ex.InnerException?.Message ?? "None"));
                sb.AppendLine("❌ STACK TRACE: " + ex.StackTrace);
            }

            return Content(sb.ToString());
        }

        [HttpGet]
        public IActionResult TestEachModel()
        {
            var sb = new StringBuilder();
            string connStr = "Data Source=.;Initial Catalog=dbSchoolManagementSystem;Integrated Security=True;Encrypt=False;TrustServerCertificate=True";

            var modelTypes = new (string Name, Type Type)[]
            {
                ("AddStudentModel", typeof(AddStudentModel)),
                ("AddClassModel", typeof(AddClassModel)),
                ("AddSectionModel", typeof(AddSectionModel)),
                ("AddRoomModel", typeof(AddRoomModel)),
                ("AddTeacherModel", typeof(AddTeacherModel)),
                ("TeacherDetailModel", typeof(TeacherDetailModel)),
                ("AddSubjectModel", typeof(AddSubjectModel)),
                ("AttendanceModel", typeof(AttendanceModel)),
                ("FeeReceiptModel", typeof(FeeReceiptModel)),
                ("FeeStructureModel", typeof(FeeStructureModel)),
                ("FeeInvoiceModel", typeof(FeeInvoiceModel)),
                ("FeePaymentModel", typeof(FeePaymentModel)),
                ("FeeSettingsModel", typeof(FeeSettingsModel)),
                ("PaymentTransactionModel", typeof(PaymentTransactionModel)),
                ("LiveClassMonitorViewModel", typeof(LiveClassMonitorViewModel)),
                ("AttendanceGridModel", typeof(AttendanceGridModel)),
                ("AttendanceReportModel", typeof(AttendanceReportModel)),
                ("AttendanceSummaryModel", typeof(AttendanceSummaryModel)),
                ("StudentAttendanceReportModel", typeof(StudentAttendanceReportModel)),
                ("StudentListViewModel", typeof(StudentListViewModel)),
                ("SchoolInfoModel", typeof(SchoolInfoModel)),
            };

            sb.AppendLine("========== TESTING EACH MODEL INDIVIDUALLY ==========");
            sb.AppendLine();

            foreach (var (name, type) in modelTypes)
            {
                try
                {
                    var optionsBuilder = new DbContextOptionsBuilder();
                    optionsBuilder.UseSqlServer(connStr);

                    using var ctx = new AddStudentDbContext.TestSingleModelContext(
                        optionsBuilder.Options,
                        type
                    );

                    var m = ctx.Model;
                    sb.AppendLine($"✅ {name} -> OK");
                }
                catch (Exception ex)
                {
                    sb.AppendLine($"❌ {name} -> CRASH: {ex.GetType().Name}: {ex.Message}");
                }
            }

            return Content(sb.ToString());
        }

        [HttpGet]
        public IActionResult TestWithoutDI()
        {
            var sb = new StringBuilder();
            sb.AppendLine("========== TEST WITHOUT DEPENDENCY INJECTION ==========");
            sb.AppendLine();

            try
            {
                string connStr = "Data Source=.;Initial Catalog=dbSchoolManagementSystem;Integrated Security=True;Encrypt=False;TrustServerCertificate=True";

                var optionsBuilder = new DbContextOptionsBuilder<AddStudentDbContext>();
                optionsBuilder.UseSqlServer(connStr);

                using var ctx = new AddStudentDbContext(optionsBuilder.Options);

                bool canConnect = ctx.Database.CanConnect();
                sb.AppendLine(canConnect ? "✅ CONNECTION: OK" : "❌ CONNECTION: FAILED");

                if (canConnect)
                {
                    var count = ctx.Students.Count();
                    sb.AppendLine($"✅ Total Students: {count}");
                }
            }
            catch (Exception ex)
            {
                sb.AppendLine("❌ ERROR: " + ex.Message);
                sb.AppendLine("❌ INNER: " + (ex.InnerException?.Message ?? "None"));
            }

            return Content(sb.ToString());
        }

        [HttpGet]
        public IActionResult TestDbContextCreation()
        {
            var sb = new StringBuilder();
            sb.AppendLine("========== DBCONTEXT CREATION TEST ==========");
            sb.AppendLine();

            try
            {
                string connStr = "Data Source=.;Initial Catalog=dbSchoolManagementSystem;Integrated Security=True;Encrypt=False;TrustServerCertificate=True";
                sb.AppendLine("Step 1: Connection string ready ✅");

                var optionsBuilder = new DbContextOptionsBuilder<AddStudentDbContext>();
                optionsBuilder.UseSqlServer(connStr);
                sb.AppendLine("Step 2: OptionsBuilder ready ✅");

                sb.AppendLine("Step 3: DbContext create kar rahe hain...");
                using var ctx = new AddStudentDbContext(optionsBuilder.Options);
                sb.AppendLine("Step 4: DbContext created ✅");

                sb.AppendLine("Step 5: Model build force kar rahe hain...");
                var model = ctx.Model;
                sb.AppendLine("Step 6: Model built successfully ✅");

                sb.AppendLine("Step 7: Connection test...");
                bool canConnect = ctx.Database.CanConnect();
                sb.AppendLine(canConnect ? "✅ CONNECTION: OK" : "❌ CONNECTION: FAILED");

                if (canConnect)
                {
                    var count = ctx.Students.Count();
                    sb.AppendLine($"✅ Total Students: {count}");
                }
            }
            catch (Exception ex)
            {
                sb.AppendLine($"❌ ERROR at: {ex.TargetSite?.Name ?? "Unknown"}");
                sb.AppendLine($"❌ ERROR TYPE: {ex.GetType().Name}");
                sb.AppendLine($"❌ ERROR MESSAGE: {ex.Message}");
                sb.AppendLine($"❌ INNER EXCEPTION: {ex.InnerException?.Message ?? "None"}");
                sb.AppendLine($"❌ STACK TRACE: {ex.StackTrace}");
            }

            return Content(sb.ToString());
        }

        [HttpGet]
        public IActionResult FindCollectionProblem()
        {
            var sb = new StringBuilder();
            string connStr = "Data Source=.;Initial Catalog=dbSchoolManagementSystem;Integrated Security=True;Encrypt=False;TrustServerCertificate=True";

            var modelTypes = new (string Name, Type Type)[]
            {
                ("AddTeacherModel", typeof(AddTeacherModel)),
                ("AddStudentModel", typeof(AddStudentModel)),
                ("AddClassModel", typeof(AddClassModel)),
                ("AddSectionModel", typeof(AddSectionModel)),
                ("FeeStructureModel", typeof(FeeStructureModel)),
                ("FeeInvoiceModel", typeof(FeeInvoiceModel)),
                ("FeePaymentModel", typeof(FeePaymentModel)),
                ("PaymentTransactionModel", typeof(PaymentTransactionModel)),
                ("FeeSettingsModel", typeof(FeeSettingsModel)),
            };

            sb.AppendLine("========== FINDING COLLECTION PROPERTY PROBLEM ==========");
            sb.AppendLine();

            foreach (var (name, type) in modelTypes)
            {
                try
                {
                    var optionsBuilder = new DbContextOptionsBuilder();
                    optionsBuilder.UseSqlServer(connStr);

                    using var ctx = new SingleEntityDbContext(optionsBuilder.Options, type);
                    var m = ctx.Model;
                    sb.AppendLine($"✅ {name} -> OK");
                }
                catch (Exception ex)
                {
                    sb.AppendLine($"❌ {name} -> CRASH: {ex.Message}");
                    sb.AppendLine($"   Inner: {ex.InnerException?.Message ?? "None"}");

                    var props = type.GetProperties()
                        .Where(p => p.PropertyType.IsGenericType &&
                                   (p.PropertyType.GetGenericTypeDefinition() == typeof(ICollection<>) ||
                                    p.PropertyType.GetGenericTypeDefinition() == typeof(List<>)))
                        .Select(p => p.Name + " (" + p.PropertyType.Name + ")");

                    sb.AppendLine($"   Collection Properties: {string.Join(", ", props)}");
                }
            }

            return Content(sb.ToString());
        }

        [HttpGet]
        public IActionResult TestTeacherModels()
        {
            var sb = new StringBuilder();
            string connStr = "Data Source=.;Initial Catalog=dbSchoolManagementSystem;Integrated Security=True;Encrypt=False;TrustServerCertificate=True";

            sb.AppendLine("========== TESTING TEACHER MODELS ==========");
            sb.AppendLine();

            var modelTypes = new (string Name, Type Type)[]
            {
                ("TeacherDetailModel", typeof(TeacherDetailModel)),
                ("AddTeacherModel", typeof(AddTeacherModel)),
            };

            foreach (var (name, type) in modelTypes)
            {
                try
                {
                    var optionsBuilder = new DbContextOptionsBuilder();
                    optionsBuilder.UseSqlServer(connStr);

                    using var ctx = new SingleEntityDbContext(optionsBuilder.Options, type);
                    var m = ctx.Model;
                    sb.AppendLine($"✅ {name} -> OK");
                }
                catch (Exception ex)
                {
                    sb.AppendLine($"❌ {name} -> CRASH: {ex.Message}");
                }
            }

            return Content(sb.ToString());
        }

        // ============================================================
        // SINGLE ENTITY DBCONTEXT - HAR EK MODEL KO ALAG TEST KAREGA
        // ============================================================

        public class SingleEntityDbContext : DbContext
        {
            private readonly Type _entityType;

            public SingleEntityDbContext(DbContextOptions options, Type entityType) : base(options)
            {
                _entityType = entityType;
            }

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                var entity = modelBuilder.Entity(_entityType);

                // ✅ Manually primary key set karo sab models ke liye
                if (_entityType == typeof(AddTeacherModel))
                {
                    entity.HasKey(nameof(AddTeacherModel.TeacherId));
                }
                else if (_entityType == typeof(TeacherDetailModel))
                {
                    entity.HasKey(nameof(TeacherDetailModel.DetailId));
                }
                else if (_entityType == typeof(AddStudentModel))
                {
                    entity.HasKey(nameof(AddStudentModel.Id));
                }
                else if (_entityType == typeof(AddClassModel))
                {
                    entity.HasKey(nameof(AddClassModel.AcID));
                }
                else if (_entityType == typeof(AddSectionModel))
                {
                    entity.HasKey(nameof(AddSectionModel.s_Id));
                }
                else if (_entityType == typeof(AddRoomModel))
                {
                    entity.HasKey(nameof(AddRoomModel.r_ID));
                }
                else if (_entityType == typeof(AddSubjectModel))
                {
                    entity.HasKey(nameof(AddSubjectModel.as_ID));
                }
                else if (_entityType == typeof(AttendanceModel))
                {
                    entity.HasKey(nameof(AttendanceModel.AttendanceID));
                }
                else if (_entityType == typeof(FeeStructureModel))
                {
                    entity.HasKey(nameof(FeeStructureModel.FeeStructureID));
                }
                else if (_entityType == typeof(FeeInvoiceModel))
                {
                    entity.HasKey(nameof(FeeInvoiceModel.InvoiceID));
                }
                else if (_entityType == typeof(FeePaymentModel))
                {
                    entity.HasKey(nameof(FeePaymentModel.PaymentID));
                }
                else if (_entityType == typeof(FeeSettingsModel))
                {
                    entity.HasKey(nameof(FeeSettingsModel.Id));
                }
                else if (_entityType == typeof(PaymentTransactionModel))
                {
                    entity.HasKey(nameof(PaymentTransactionModel.Id));
                }
                else if (_entityType == typeof(SchoolInfoModel))
                {
                    entity.HasKey(nameof(SchoolInfoModel.SchoolId));
                }

                base.OnModelCreating(modelBuilder);
            }
        }


        [HttpGet]
        public IActionResult FindAllCollections()
        {
            var sb = new StringBuilder();
            sb.AppendLine("========== FINDING ALL COLLECTION PROPERTIES ==========");
            sb.AppendLine();

            var allModels = new Type[]
            {
        typeof(AddStudentModel),
        typeof(AddClassModel),
        typeof(AddSectionModel),
        typeof(AddRoomModel),
        typeof(AddTeacherModel),
        typeof(TeacherDetailModel),
        typeof(AddSubjectModel),
        typeof(AttendanceModel),
        typeof(FeeStructureModel),
        typeof(FeeInvoiceModel),
        typeof(FeePaymentModel),
        typeof(FeeSettingsModel),
        typeof(PaymentTransactionModel),
        typeof(SchoolInfoModel),
            };

            foreach (var type in allModels)
            {
                var collections = type.GetProperties()
                    .Where(p => p.PropertyType.IsGenericType &&
                               (p.PropertyType.GetGenericTypeDefinition() == typeof(ICollection<>) ||
                                p.PropertyType.GetGenericTypeDefinition() == typeof(List<>)))
                    .Select(p => $"{p.Name} ({p.PropertyType.Name})")
                    .ToList();

                if (collections.Any())
                {
                    sb.AppendLine($"📦 {type.Name}: {string.Join(", ", collections)}");
                }
                else
                {
                    sb.AppendLine($"✅ {type.Name}: No collections");
                }
            }

            return Content(sb.ToString());
        }

        [HttpGet]
        public IActionResult TestDirectConnection()
        {
            var sb = new StringBuilder();
            sb.AppendLine("========== DIRECT DATABASE TEST (NO EF) ==========");
            sb.AppendLine();

            string connStr = "Data Source=.;Initial Catalog=dbSchoolManagementSystem;Integrated Security=True;Encrypt=False;TrustServerCertificate=True";

            try
            {
                using (var conn = new Microsoft.Data.SqlClient.SqlConnection(connStr))
                {
                    conn.Open();
                    sb.AppendLine("✅ Connection Open Successfully!");

                    // Check if database exists
                    var dbName = conn.Database;
                    sb.AppendLine($"📁 Database: {dbName}");
                    sb.AppendLine($"🔧 Server: {conn.DataSource}");
                    sb.AppendLine($"🔧 Version: {conn.ServerVersion}");

                    // Check tables
                    var cmd = new Microsoft.Data.SqlClient.SqlCommand(
                        "SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE='BASE TABLE'",
                        conn);

                    var tables = new List<string>();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            tables.Add(reader.GetString(0));
                        }
                    }

                    sb.AppendLine($"📊 Total Tables Found: {tables.Count}");
                    foreach (var table in tables.Take(20)) // First 20 tables
                    {
                        sb.AppendLine($"   - {table}");
                    }

                    conn.Close();
                }
                sb.AppendLine();
                sb.AppendLine("✅ DATABASE CONNECTION TEST COMPLETE!");
            }
            catch (Exception ex)
            {
                sb.AppendLine($"❌ ERROR: {ex.Message}");
                sb.AppendLine($"❌ INNER: {ex.InnerException?.Message ?? "None"}");
                sb.AppendLine($"❌ STACK: {ex.StackTrace}");
            }

            return Content(sb.ToString());
        }
    }
}