using DashboardDesign.Models;
using Microsoft.EntityFrameworkCore;

namespace DashboardDesign.Data
{
    public class AddStudentDbContext : DbContext
    {
        public AddStudentDbContext(DbContextOptions<AddStudentDbContext> options)
            : base(options)
        {
        }

        public DbSet<AddStudentModel> Students { get; set; }
        public DbSet<AddClassModel> Class { get; set; }
        public DbSet<AddSectionModel> Section { get; set; }
        public DbSet<AddRoomModel> Room { get; set; }
        public DbSet<AddTeacherModel> Teachers { get; set; }
        public DbSet<TeacherDetailModel> TeacherDetails { get; set; }
        public DbSet<AddSubjectModel> SubjectModel { get; set; }
        public DbSet<AttendanceModel> Attendance { get; set; }
        public DbSet<FeeReceiptModel> FeeReceiptReport { get; set; }
        public DbSet<FeeStructureModel> FeeStructures { get; set; }
        public DbSet<FeeInvoiceModel> FeeInvoices { get; set; }
        public DbSet<FeePaymentModel> FeePayments { get; set; }
        public DbSet<FeeSettingsModel> FeeSettings { get; set; }
        public DbSet<PaymentTransactionModel> PaymentTransactions { get; set; }
        public DbSet<LiveClassMonitorViewModel> LiveClassMonitor { get; set; }
        public DbSet<AttendanceGridModel> AttendanceGrid { get; set; }
        public DbSet<AttendanceReportModel> AttendanceReport { get; set; }
        public DbSet<AttendanceSummaryModel> AttendanceSummary { get; set; }
        public DbSet<StudentAttendanceReportModel> StudentAttendanceReport { get; set; }
        public DbSet<StudentListViewModel> StudentList { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ============================================================
            // 1️⃣ PEHLE SAB HASNOKY MODELS CONFIGURE KARO
            // ============================================================
            modelBuilder.Entity<LiveClassMonitorViewModel>().HasNoKey().ToView(null);
            modelBuilder.Entity<AttendanceGridModel>().HasNoKey().ToView(null);
            modelBuilder.Entity<AttendanceReportModel>().HasNoKey().ToView(null);
            modelBuilder.Entity<AttendanceSummaryModel>().HasNoKey().ToView(null);
            modelBuilder.Entity<StudentAttendanceReportModel>().HasNoKey().ToView(null);
            modelBuilder.Entity<FeeReceiptModel>().HasNoKey().ToView(null);
            modelBuilder.Entity<StudentListViewModel>().HasNoKey().ToView(null);

            // ============================================================
            // 2️⃣ NORMAL TABLE CONFIGURATIONS
            // ============================================================

            // STUDENT
            modelBuilder.Entity<AddStudentModel>(entity =>
            {
                entity.ToTable("tblStudents");
                entity.HasKey(x => x.Id);
                entity.Property(x => x.Name).IsRequired().HasMaxLength(100);
                entity.Property(x => x.Phone).HasMaxLength(20);
                entity.Property(x => x.ClassID).IsRequired();
                entity.Property(x => x.SectionID).IsRequired();
                entity.Property(x => x.Gender).HasMaxLength(10);
                entity.Property(x => x.Address).HasMaxLength(500);
                entity.Property(x => x.FatherName).HasMaxLength(100);
                entity.Property(x => x.FatherPhone).HasMaxLength(20);
                entity.Property(x => x.RollNumber).HasMaxLength(50);
                entity.Property(x => x.RegistrationNumber).HasMaxLength(50);
                entity.Property(x => x.FamilyCode).HasMaxLength(50);
                entity.Property(x => x.Status).HasMaxLength(20).HasDefaultValue("Active");
                entity.Property(x => x.CreatedDate).IsRequired();
                entity.Property(x => x.StudentPic).HasMaxLength(500).IsRequired(false);
                entity.Property(x => x.Barcode).HasMaxLength(100).IsRequired(false);
                entity.Property(x => x.LastPaidDate).HasColumnType("date").IsRequired(false);
                entity.HasIndex(x => x.Barcode).IsUnique();
                entity.HasIndex(x => x.RegistrationNumber).IsUnique();
                entity.HasIndex(x => x.RollNumber);
                entity.HasIndex(x => x.ClassID);
                entity.HasIndex(x => x.Status);
                entity.HasIndex(x => x.LastPaidDate);
            });

            // CLASS
            modelBuilder.Entity<AddClassModel>(entity =>
            {
                entity.ToTable("tblAddClass");
                entity.HasKey(x => x.AcID);
                entity.Property(x => x.AcName).HasMaxLength(100).IsRequired();
            });

            // SECTION
            modelBuilder.Entity<AddSectionModel>(entity =>
            {
                entity.ToTable("tblSection");
                entity.HasKey(x => x.s_Id);
                entity.Property(x => x.s_Name).HasMaxLength(100).IsRequired();
            });

            // SUBJECT
            modelBuilder.Entity<AddSubjectModel>(entity =>
            {
                entity.ToTable("tblAddSubject");
                entity.HasKey(x => x.as_ID);
                entity.Property(x => x.as_SubjectName).HasMaxLength(100).IsRequired();
            });

            // ROOM
            modelBuilder.Entity<AddRoomModel>(entity =>
            {
                entity.ToTable("tblRoomNo");
                entity.HasKey(x => x.r_ID);
                entity.Property(x => x.r_Name).HasMaxLength(100).IsRequired();
            });

            // ATTENDANCE
            modelBuilder.Entity<AttendanceModel>(entity =>
            {
                entity.ToTable("tblAttendance");
                entity.HasKey(x => x.AttendanceID);
                entity.Property(x => x.PersonID).IsRequired();
                entity.Property(x => x.ClassID).IsRequired();
                entity.Property(x => x.SectionID).IsRequired();
                entity.Property(x => x.AttendanceDate).HasColumnType("date").IsRequired();
                entity.Property(x => x.Status).HasMaxLength(20).IsRequired();
            });

            // TEACHER (TeacherDetails [NotMapped] hai toh ignore karne ki zaroorat nahi)
            modelBuilder.Entity<AddTeacherModel>(entity =>
            {
                entity.ToTable("tblTeacher");
                entity.HasKey(x => x.TeacherId);
                entity.Property(x => x.FullName).HasMaxLength(100).IsRequired(false);
                entity.Property(x => x.FatherName).HasMaxLength(100).IsRequired(false);
                entity.Property(x => x.CNIC).HasMaxLength(20).IsRequired(false);
                entity.Property(x => x.Gender).HasMaxLength(10).IsRequired(false);
                entity.Property(x => x.MobileNumber).HasMaxLength(20).IsRequired(false);
                entity.Property(x => x.Email).HasMaxLength(100).IsRequired(false);
                entity.Property(x => x.Address).HasMaxLength(500).IsRequired(false);
                entity.Property(x => x.Status).HasMaxLength(20).HasDefaultValue("Active");
                entity.Property(x => x.Salary).HasColumnType("decimal(18,2)").IsRequired(false);
            });

            // TEACHER DETAIL (Teacher [NotMapped] hai toh ignore karne ki zaroorat nahi)
            modelBuilder.Entity<TeacherDetailModel>(entity =>
            {
                entity.ToTable("tblTeacherDetail");
                entity.HasKey(x => x.DetailId);
                entity.Property(x => x.Day).HasMaxLength(20).IsRequired(false);
                entity.Property(x => x.StartTime).HasMaxLength(20).IsRequired(false);
                entity.Property(x => x.EndTime).HasMaxLength(20).IsRequired(false);
                entity.Property(x => x.Remarks).HasMaxLength(500).IsRequired(false);
                entity.HasIndex(x => x.TeacherId);
                entity.HasIndex(x => x.SubjectID);
                entity.HasIndex(x => x.ClassID);
                entity.HasIndex(x => x.RoomID);
                entity.HasIndex(x => x.SectionID);
            });

            // FEE STRUCTURE
            modelBuilder.Entity<FeeStructureModel>(entity =>
            {
                entity.ToTable("tblFeeStructure");
                entity.HasKey(x => x.FeeStructureID);
                entity.Property(x => x.FeeName).HasMaxLength(100).IsRequired();
                entity.Property(x => x.Amount).HasColumnType("decimal(18,2)").IsRequired();
                entity.Property(x => x.FeeType).HasMaxLength(20);
                entity.Property(x => x.SessionYear).HasMaxLength(20);
                entity.Property(x => x.Status).HasDefaultValue(true);
            });

            // FEE INVOICE
            modelBuilder.Entity<FeeInvoiceModel>(entity =>
            {
                entity.ToTable("tblFeeInvoice");
                entity.HasKey(x => x.InvoiceID);
                entity.Property(x => x.StudentID).IsRequired();
                entity.Property(x => x.FeeName).HasMaxLength(100).IsRequired(false);
                entity.Property(x => x.TotalAmount).HasColumnType("decimal(18,2)").IsRequired();
                entity.Property(x => x.DiscountAmount).HasColumnType("decimal(18,2)").HasDefaultValue(0);
                entity.Property(x => x.FineAmount).HasColumnType("decimal(18,2)").HasDefaultValue(0);
                entity.Property(x => x.NetAmount).HasColumnType("decimal(18,2)").IsRequired();
                entity.Property(x => x.PaidAmount).HasColumnType("decimal(18,2)").HasDefaultValue(0);
                entity.Property(x => x.RemainingAmount).HasColumnType("decimal(18,2)").HasDefaultValue(0);
                entity.Property(x => x.Status).HasMaxLength(20).HasDefaultValue("Unpaid");
                entity.Property(x => x.CreatedDate).IsRequired().HasDefaultValueSql("GETDATE()");
            });

            // FEE PAYMENT
            modelBuilder.Entity<FeePaymentModel>(entity =>
            {
                entity.ToTable("tblFeePayment");
                entity.HasKey(x => x.PaymentID);
                entity.Property(x => x.InvoiceID).IsRequired();
                entity.Property(x => x.AmountPaid).HasColumnType("decimal(18,2)").IsRequired();
                entity.Property(x => x.PaymentDate).IsRequired().HasDefaultValueSql("GETDATE()");
                entity.Property(x => x.PaymentMethod).HasMaxLength(50).HasDefaultValue("Cash");
                entity.Property(x => x.ReceiptNo).HasMaxLength(50).IsRequired();
                entity.Property(x => x.Remarks).HasMaxLength(250).IsRequired(false);
                entity.HasIndex(x => x.ReceiptNo).IsUnique();
            });

            // FEE SETTINGS
            modelBuilder.Entity<FeeSettingsModel>(entity =>
            {
                entity.ToTable("tblFeeSettings");
                entity.HasKey(x => x.Id);
                entity.Property(x => x.ClassID).IsRequired();
                entity.Property(x => x.MonthlyFee).HasColumnType("decimal(18,2)").IsRequired();
                entity.Property(x => x.AnnualFee).HasColumnType("decimal(18,2)").IsRequired(false);
                entity.Property(x => x.BusFee).HasColumnType("decimal(18,2)").IsRequired(false);
                entity.Property(x => x.LateFeePerDay).HasColumnType("decimal(18,2)").HasDefaultValue(50);
                entity.Property(x => x.MaxLateFee).HasColumnType("decimal(18,2)").HasDefaultValue(1000);
                entity.Property(x => x.DueDay).HasDefaultValue(10);
                entity.Property(x => x.GracePeriodDays).HasDefaultValue(0);
                entity.Property(x => x.EffectiveFrom).HasColumnType("date").IsRequired(false);
                entity.Property(x => x.EffectiveTo).HasColumnType("date").IsRequired(false);
                entity.Property(x => x.IsActive).HasDefaultValue(true);
                entity.Property(x => x.CreatedDate).HasColumnType("datetime2").HasDefaultValueSql("GETDATE()");
                entity.Property(x => x.UpdatedDate).HasColumnType("datetime2").IsRequired(false);
                entity.HasIndex(x => x.ClassID);
                entity.HasIndex(x => x.IsActive);
                entity.HasIndex(x => new { x.ClassID, x.IsActive }).HasFilter("[IsActive] = 1").IsUnique();
            });

            // PAYMENT TRANSACTION
            modelBuilder.Entity<PaymentTransactionModel>(entity =>
            {
                entity.ToTable("tblPaymentTransactions");
                entity.HasKey(x => x.Id);
                entity.Property(x => x.StudentId).IsRequired();
                entity.Property(x => x.Amount).HasColumnType("decimal(18,2)").IsRequired();
                entity.Property(x => x.PaymentDate).HasColumnType("datetime2").IsRequired();
                entity.Property(x => x.PaymentMethod).HasMaxLength(50).IsRequired();
                entity.Property(x => x.BankName).HasMaxLength(100).IsRequired(false);
                entity.Property(x => x.ChequeNo).HasMaxLength(50).IsRequired(false);
                entity.Property(x => x.TransactionId).HasMaxLength(100).IsRequired(false);
                entity.Property(x => x.ReceiptNo).HasMaxLength(50).IsRequired();
                entity.Property(x => x.Status).HasMaxLength(20).HasDefaultValue("Success");
                entity.Property(x => x.CreatedDate).HasColumnType("datetime2").HasDefaultValueSql("GETDATE()");
                entity.Property(x => x.Month).HasMaxLength(7).IsRequired(false);
                entity.Property(x => x.Remarks).HasMaxLength(500).IsRequired(false);
                entity.HasIndex(x => x.StudentId);
                entity.HasIndex(x => x.ReceiptNo).IsUnique();
                entity.HasIndex(x => x.PaymentDate);
                entity.HasIndex(x => x.Month);
                entity.HasIndex(x => x.Status);
            });

            base.OnModelCreating(modelBuilder);
        }

        public class TestSingleModelContext : DbContext
        {
            private readonly Type _entityType;

            public TestSingleModelContext(DbContextOptions options, Type entityType)
                : base(options)
            {
                _entityType = entityType;
            }

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                modelBuilder.Entity(_entityType);
                base.OnModelCreating(modelBuilder);
            }
        }
    }
}