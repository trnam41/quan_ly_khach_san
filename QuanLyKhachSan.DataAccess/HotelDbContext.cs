using System.Configuration;
using Microsoft.EntityFrameworkCore;
using QuanLyKhachSan.DataAccess.Entities;

namespace QuanLyKhachSan.DataAccess;

public class HotelDbContext : DbContext
{
    public const string ConnectionStringName = "HotelDbConnection";

    public HotelDbContext()
    {
    }

    public HotelDbContext(DbContextOptions<HotelDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Room> Rooms => Set<Room>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<HotelService> HotelServices => Set<HotelService>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<BookingDetail> BookingDetails => Set<BookingDetail>();

    public override async Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        try
        {
            return await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
        }
        finally
        {
            ChangeTracker.Clear();
        }
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            string connectionString = GetConnectionString();
            optionsBuilder.UseSqlServer(connectionString);
        }
    }

    private static string GetConnectionString()
    {
        string? connectionString = ConfigurationManager.ConnectionStrings[ConnectionStringName]?.ConnectionString;

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            string[] candidateConfigPaths =
            {
                Path.Combine(AppContext.BaseDirectory, "QuanLyKhachSan.View.dll.config"),
                Path.Combine(AppContext.BaseDirectory, "App.config")
            };

            foreach (string configPath in candidateConfigPaths)
            {
                if (!File.Exists(configPath))
                    continue;

                var fileMap = new ExeConfigurationFileMap { ExeConfigFilename = configPath };
                Configuration config = ConfigurationManager.OpenMappedExeConfiguration(fileMap, ConfigurationUserLevel.None);
                connectionString = config.ConnectionStrings.ConnectionStrings[ConnectionStringName]?.ConnectionString;
                if (!string.IsNullOrWhiteSpace(connectionString))
                    break;
            }
        }

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                $"Không tìm thấy chuỗi kết nối '{ConnectionStringName}' trong tệp App.config.");
        }

        return connectionString;
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // 1. Unique Index (chặn trùng dữ liệu ở tầng DB)
        modelBuilder.Entity<User>().HasIndex(u => u.Username).IsUnique();
        modelBuilder.Entity<Room>().HasIndex(r => r.RoomNumber).IsUnique();
        modelBuilder.Entity<Customer>().HasIndex(c => c.IdentityCard).IsUnique();

        // 2. Lưu Enum dưới dạng chuỗi để dễ đọc trong SQL Server (giống mẫu)
        modelBuilder.Entity<User>().Property(u => u.Role).HasConversion<string>();
        modelBuilder.Entity<User>().Property(u => u.Status).HasConversion<string>();
        modelBuilder.Entity<Room>().Property(r => r.RoomType).HasConversion<string>();
        modelBuilder.Entity<Room>().Property(r => r.Status).HasConversion<string>();
        modelBuilder.Entity<Booking>().Property(b => b.Status).HasConversion<string>();

        // 3. Độ chính xác cho các cột tiền tệ
        modelBuilder.Entity<Room>().Property(r => r.PricePerNight).HasColumnType("decimal(18,2)");
        modelBuilder.Entity<HotelService>().Property(s => s.UnitPrice).HasColumnType("decimal(18,2)");
        modelBuilder.Entity<Booking>().Property(b => b.TotalAmount).HasColumnType("decimal(18,2)");
        modelBuilder.Entity<BookingDetail>().Property(d => d.UnitPrice).HasColumnType("decimal(18,2)");

        // 4. Quan hệ khóa ngoại (DeleteBehavior.Restrict để bảo vệ lịch sử)
        modelBuilder.Entity<Booking>()
            .HasOne(b => b.Customer)
            .WithMany(c => c.Bookings)
            .HasForeignKey(b => b.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Booking>()
            .HasOne(b => b.Room)
            .WithMany(r => r.Bookings)
            .HasForeignKey(b => b.RoomId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Booking>()
            .HasOne(b => b.User)
            .WithMany(u => u.Bookings)
            .HasForeignKey(b => b.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<BookingDetail>()
            .HasOne(d => d.Booking)
            .WithMany(b => b.BookingDetails)
            .HasForeignKey(d => d.BookingId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<BookingDetail>()
            .HasOne(d => d.HotelService)
            .WithMany(s => s.BookingDetails)
            .HasForeignKey(d => d.ServiceId)
            .OnDelete(DeleteBehavior.Restrict);

        // 5. Seed Data (cố định) cho cả 3 thành viên test song song
        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        // Mật khẩu mặc định của cả 2 tài khoản đều là: 123456 (đã băm PBKDF2-SHA256 600.000 vòng)
        modelBuilder.Entity<User>().HasData(
            new User
            {
                UserId = 1,
                Username = "admin",
                PasswordHash = "pbkdf2:CwwNDg8QERITFBUWFxgZGg==:IpYtY7bmxhzdquyia6A11ISCdQ+7xwvkrlDRH4ba5Po=",
                FullName = "Quản trị hệ thống",
                Role = UserRole.Admin,
                Status = UserStatus.Active
            },
            new User
            {
                UserId = 2,
                Username = "letan",
                PasswordHash = "pbkdf2:GxwdHh8gISIjJCUmJygpKg==:kVPs/O9klFyy9E/pxg7N/Bo3oWAeH3iGb7H6ETHuMa8=",
                FullName = "Nguyễn Thu Hà",
                Role = UserRole.Receptionist,
                Status = UserStatus.Active
            }
        );

        modelBuilder.Entity<Room>().HasData(
            new Room { RoomId = 1, RoomNumber = "101", RoomType = RoomType.Single, Floor = 1, PricePerNight = 500_000m, Status = RoomStatus.Available, Description = "Phòng đơn tiêu chuẩn tầng 1" },
            new Room { RoomId = 2, RoomNumber = "102", RoomType = RoomType.Double, Floor = 1, PricePerNight = 750_000m, Status = RoomStatus.Occupied, Description = "Phòng đôi 2 giường tầng 1" },
            new Room { RoomId = 3, RoomNumber = "103", RoomType = RoomType.Single, Floor = 1, PricePerNight = 500_000m, Status = RoomStatus.Available, Description = "Phòng đơn gần sảnh" },
            new Room { RoomId = 4, RoomNumber = "201", RoomType = RoomType.Double, Floor = 2, PricePerNight = 800_000m, Status = RoomStatus.Available, Description = "Phòng đôi view phố" },
            new Room { RoomId = 5, RoomNumber = "202", RoomType = RoomType.Double, Floor = 2, PricePerNight = 800_000m, Status = RoomStatus.Available, Description = "Phòng đôi có ban công" },
            new Room { RoomId = 6, RoomNumber = "203", RoomType = RoomType.VIP, Floor = 2, PricePerNight = 1_400_000m, Status = RoomStatus.Available, Description = "Phòng VIP tầng 2" },
            new Room { RoomId = 7, RoomNumber = "204", RoomType = RoomType.Single, Floor = 2, PricePerNight = 550_000m, Status = RoomStatus.Available, Description = "Phòng đơn yên tĩnh" },
            new Room { RoomId = 8, RoomNumber = "301", RoomType = RoomType.VIP, Floor = 3, PricePerNight = 1_500_000m, Status = RoomStatus.Available, Description = "Phòng VIP view toàn cảnh" },
            new Room { RoomId = 9, RoomNumber = "302", RoomType = RoomType.Suite, Floor = 3, PricePerNight = 2_500_000m, Status = RoomStatus.Available, Description = "Phòng Suite cao cấp" },
            new Room { RoomId = 10, RoomNumber = "303", RoomType = RoomType.Double, Floor = 3, PricePerNight = 800_000m, Status = RoomStatus.Maintenance, Description = "Đang bảo trì điều hòa" }
        );

        modelBuilder.Entity<Customer>().HasData(
            new Customer { CustomerId = 1, FullName = "Trần Minh Quân", IdentityCard = "001095000001", Phone = "0901234561", Email = "quan.tm@example.com", Address = "Hà Nội" },
            new Customer { CustomerId = 2, FullName = "Lê Thị Lan Anh", IdentityCard = "001096000002", Phone = "0901234562", Email = "lananh.lt@example.com", Address = "Hải Phòng" },
            new Customer { CustomerId = 3, FullName = "Phạm Văn Đức", IdentityCard = "001097000003", Phone = "0901234563", Email = "duc.pv@example.com", Address = "Đà Nẵng" },
            new Customer { CustomerId = 4, FullName = "Hoàng Thu Trang", IdentityCard = "001098000004", Phone = "0901234564", Email = "trang.ht@example.com", Address = "TP. Hồ Chí Minh" },
            new Customer { CustomerId = 5, FullName = "Vũ Quốc Bảo", IdentityCard = "001099000005", Phone = "0901234565", Email = "bao.vq@example.com", Address = "Cần Thơ" }
        );

        modelBuilder.Entity<HotelService>().HasData(
            new HotelService { ServiceId = 1, ServiceName = "Ăn sáng buffet", UnitPrice = 150_000m, Unit = "Suất", IsActive = true },
            new HotelService { ServiceId = 2, ServiceName = "Giặt ủi nhanh", UnitPrice = 80_000m, Unit = "Lần", IsActive = true },
            new HotelService { ServiceId = 3, ServiceName = "Nước suối Lavie", UnitPrice = 20_000m, Unit = "Chai", IsActive = true },
            new HotelService { ServiceId = 4, ServiceName = "Đưa đón sân bay", UnitPrice = 350_000m, Unit = "Chuyến", IsActive = true },
            new HotelService { ServiceId = 5, ServiceName = "Spa thư giãn", UnitPrice = 400_000m, Unit = "Suất", IsActive = true },
            new HotelService { ServiceId = 6, ServiceName = "Thuê xe máy", UnitPrice = 150_000m, Unit = "Ngày", IsActive = true }
        );

        // 3 đơn mẫu đủ 3 trạng thái: CheckedOut (TV2 báo cáo), CheckedIn (TV3 checkout), Confirmed (TV3 checkin/hủy)
        modelBuilder.Entity<Booking>().HasData(
            new Booking
            {
                BookingId = 1,
                CustomerId = 1,
                RoomId = 1,
                UserId = 2,
                CheckInDate = new DateTime(2026, 12, 10),
                CheckOutDate = new DateTime(2026, 12, 12),
                Status = BookingStatus.CheckedOut,
                TotalAmount = 1_340_000m,
                CreatedAt = new DateTime(2026, 12, 9, 10, 0, 0)
            },
            new Booking
            {
                BookingId = 2,
                CustomerId = 2,
                RoomId = 2,
                UserId = 2,
                CheckInDate = new DateTime(2026, 12, 16),
                CheckOutDate = new DateTime(2026, 12, 18),
                Status = BookingStatus.CheckedIn,
                TotalAmount = 0m,
                CreatedAt = new DateTime(2026, 12, 15, 14, 0, 0)
            },
            new Booking
            {
                BookingId = 3,
                CustomerId = 3,
                RoomId = 4,
                UserId = 2,
                CheckInDate = new DateTime(2026, 12, 20),
                CheckOutDate = new DateTime(2026, 12, 22),
                Status = BookingStatus.Confirmed,
                TotalAmount = 0m,
                CreatedAt = new DateTime(2026, 12, 16, 9, 30, 0)
            }
        );

        modelBuilder.Entity<BookingDetail>().HasData(
            new BookingDetail { BookingDetailId = 1, BookingId = 1, ServiceId = 1, Quantity = 2, UnitPrice = 150_000m },
            new BookingDetail { BookingDetailId = 2, BookingId = 1, ServiceId = 3, Quantity = 2, UnitPrice = 20_000m },
            new BookingDetail { BookingDetailId = 3, BookingId = 2, ServiceId = 2, Quantity = 1, UnitPrice = 80_000m }
        );
    }
}