using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace QuanLyKhachSan.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    CustomerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    IdentityCard = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.CustomerId);
                });

            migrationBuilder.CreateTable(
                name: "HotelServices",
                columns: table => new
                {
                    ServiceId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ServiceName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HotelServices", x => x.ServiceId);
                });

            migrationBuilder.CreateTable(
                name: "Rooms",
                columns: table => new
                {
                    RoomId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RoomNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    RoomType = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Floor = table.Column<int>(type: "int", nullable: false),
                    PricePerNight = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Rooms", x => x.RoomId);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "Bookings",
                columns: table => new
                {
                    BookingId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    RoomId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    CheckInDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CheckOutDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Bookings", x => x.BookingId);
                    table.ForeignKey(
                        name: "FK_Bookings_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Bookings_Rooms_RoomId",
                        column: x => x.RoomId,
                        principalTable: "Rooms",
                        principalColumn: "RoomId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Bookings_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "BookingDetails",
                columns: table => new
                {
                    BookingDetailId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BookingId = table.Column<int>(type: "int", nullable: false),
                    ServiceId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BookingDetails", x => x.BookingDetailId);
                    table.ForeignKey(
                        name: "FK_BookingDetails_Bookings_BookingId",
                        column: x => x.BookingId,
                        principalTable: "Bookings",
                        principalColumn: "BookingId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_BookingDetails_HotelServices_ServiceId",
                        column: x => x.ServiceId,
                        principalTable: "HotelServices",
                        principalColumn: "ServiceId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "Email", "FullName", "IdentityCard", "Phone" },
                values: new object[,]
                {
                    { 1, "Hà Nội", "quan.tm@example.com", "Trần Minh Quân", "001095000001", "0901234561" },
                    { 2, "Hải Phòng", "lananh.lt@example.com", "Lê Thị Lan Anh", "001096000002", "0901234562" },
                    { 3, "Đà Nẵng", "duc.pv@example.com", "Phạm Văn Đức", "001097000003", "0901234563" },
                    { 4, "TP. Hồ Chí Minh", "trang.ht@example.com", "Hoàng Thu Trang", "001098000004", "0901234564" },
                    { 5, "Cần Thơ", "bao.vq@example.com", "Vũ Quốc Bảo", "001099000005", "0901234565" }
                });

            migrationBuilder.InsertData(
                table: "HotelServices",
                columns: new[] { "ServiceId", "IsActive", "ServiceName", "Unit", "UnitPrice" },
                values: new object[,]
                {
                    { 1, true, "Ăn sáng buffet", "Suất", 150000m },
                    { 2, true, "Giặt ủi nhanh", "Lần", 80000m },
                    { 3, true, "Nước suối Lavie", "Chai", 20000m },
                    { 4, true, "Đưa đón sân bay", "Chuyến", 350000m },
                    { 5, true, "Spa thư giãn", "Suất", 400000m },
                    { 6, true, "Thuê xe máy", "Ngày", 150000m }
                });

            migrationBuilder.InsertData(
                table: "Rooms",
                columns: new[] { "RoomId", "Description", "Floor", "PricePerNight", "RoomNumber", "RoomType", "Status" },
                values: new object[,]
                {
                    { 1, "Phòng đơn tiêu chuẩn tầng 1", 1, 500000m, "101", "Single", "Available" },
                    { 2, "Phòng đôi 2 giường tầng 1", 1, 750000m, "102", "Double", "Occupied" },
                    { 3, "Phòng đơn gần sảnh", 1, 500000m, "103", "Single", "Available" },
                    { 4, "Phòng đôi view phố", 2, 800000m, "201", "Double", "Available" },
                    { 5, "Phòng đôi có ban công", 2, 800000m, "202", "Double", "Available" },
                    { 6, "Phòng VIP tầng 2", 2, 1400000m, "203", "VIP", "Available" },
                    { 7, "Phòng đơn yên tĩnh", 2, 550000m, "204", "Single", "Available" },
                    { 8, "Phòng VIP view toàn cảnh", 3, 1500000m, "301", "VIP", "Available" },
                    { 9, "Phòng Suite cao cấp", 3, 2500000m, "302", "Suite", "Available" },
                    { 10, "Đang bảo trì điều hòa", 3, 800000m, "303", "Double", "Maintenance" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "FullName", "PasswordHash", "Role", "Status", "Username" },
                values: new object[,]
                {
                    { 1, "Quản trị hệ thống", "pbkdf2:CwwNDg8QERITFBUWFxgZGg==:IpYtY7bmxhzdquyia6A11ISCdQ+7xwvkrlDRH4ba5Po=", "Admin", "Active", "admin" },
                    { 2, "Nguyễn Thu Hà", "pbkdf2:GxwdHh8gISIjJCUmJygpKg==:kVPs/O9klFyy9E/pxg7N/Bo3oWAeH3iGb7H6ETHuMa8=", "Receptionist", "Active", "letan" }
                });

            migrationBuilder.InsertData(
                table: "Bookings",
                columns: new[] { "BookingId", "CheckInDate", "CheckOutDate", "CreatedAt", "CustomerId", "RoomId", "Status", "TotalAmount", "UserId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 12, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 9, 10, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, "CheckedOut", 1340000m, 2 },
                    { 2, new DateTime(2026, 12, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 15, 14, 0, 0, 0, DateTimeKind.Unspecified), 2, 2, "CheckedIn", 0m, 2 },
                    { 3, new DateTime(2026, 12, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 12, 16, 9, 30, 0, 0, DateTimeKind.Unspecified), 3, 4, "Confirmed", 0m, 2 }
                });

            migrationBuilder.InsertData(
                table: "BookingDetails",
                columns: new[] { "BookingDetailId", "BookingId", "Quantity", "ServiceId", "UnitPrice" },
                values: new object[,]
                {
                    { 1, 1, 2, 1, 150000m },
                    { 2, 1, 2, 3, 20000m },
                    { 3, 2, 1, 2, 80000m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_BookingDetails_BookingId",
                table: "BookingDetails",
                column: "BookingId");

            migrationBuilder.CreateIndex(
                name: "IX_BookingDetails_ServiceId",
                table: "BookingDetails",
                column: "ServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_CustomerId",
                table: "Bookings",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_RoomId",
                table: "Bookings",
                column: "RoomId");

            migrationBuilder.CreateIndex(
                name: "IX_Bookings_UserId",
                table: "Bookings",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Customers_IdentityCard",
                table: "Customers",
                column: "IdentityCard",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Rooms_RoomNumber",
                table: "Rooms",
                column: "RoomNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BookingDetails");

            migrationBuilder.DropTable(
                name: "Bookings");

            migrationBuilder.DropTable(
                name: "HotelServices");

            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "Rooms");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
