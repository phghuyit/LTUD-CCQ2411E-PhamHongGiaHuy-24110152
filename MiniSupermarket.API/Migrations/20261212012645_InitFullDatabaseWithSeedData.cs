using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class InitFullDatabaseWithSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.CategoryId);
                });

            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    CustomerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    RewardPoints = table.Column<int>(type: "int", nullable: false),
                    MembershipRank = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.CustomerId);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    ProductId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Barcode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    StockQuantity = table.Column<int>(type: "int", nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.ProductId);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "CategoryId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    OrderId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    CashierUsername = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TotalItems = table.Column<int>(type: "int", nullable: false),
                    FinalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    RewardPoints = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.OrderId);
                    table.ForeignKey(
                        name: "FK_Orders_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrderDetails",
                columns: table => new
                {
                    OrderDetailId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LineTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderDetails", x => x.OrderDetailId);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName", "Description" },
                values: new object[,]
                {
                    { 1, "Trà chanh & Trà trái cây", "Trà chanh giã tay, trà tắc, trà đào, trà vải tươi mát" },
                    { 2, "Trà sữa & Topping", "Trà sữa trân châu, matcha kem cheese, topping nhà làm" },
                    { 3, "Nước giải khát & Soda", "Soda trái cây, nước ngọt lon, nước khoáng đóng chai" },
                    { 4, "Cà phê & Cacao pha sẵn", "Cà phê sữa đá, bạc xỉu, cacao dầm đá" },
                    { 5, "Đồ ăn vặt chiên rán", "Cá viên chiên, xúc xích nướng đá, khoai tây lắc phô mai" },
                    { 6, "Bánh tráng trộn & Đồ khô", "Bánh tráng trộn Tây Ninh, khô gà lá chanh, hướng dương" },
                    { 7, "Snack & Bim bim đóng gói", "Snack khoai tây, bim bim tôm cay, bắp rang bơ" },
                    { 8, "Bánh ngọt & Bánh quy", "Bánh quy bơ, bánh bông lan, bánh quế cuộn" },
                    { 9, "Kẹo & Thạch rau câu", "Kẹo dẻo trái cây, kẹo ngậm bạc hà, thạch dừa" },
                    { 10, "Sữa & Sữa chua uống", "Sữa tươi tiệt trùng, sữa chua uống men sống, sữa trái cây" },
                    { 11, "Mì ly & Đồ ăn nhanh", "Mì ly ăn liền, miến ly, xúc xích tiệt trùng" },
                    { 12, "Kem & Đồ uống đá xay", "Kem que trái cây, đá xay socola, yaourt đá" },
                    { 13, "Nguyên liệu pha chế", "Trà khô ủ lạnh, siro trái cây, bột béo pha chế" },
                    { 14, "Tiện ích & Văn phòng phẩm nhỏ", "Khăn giấy rút, bật lửa, bút bi, khẩu trang y tế" },
                    { 15, "Vật tư đóng gói POS", "Ly nhựa nắp cầu, ống hút, túi chữ T, giấy in bill k80" }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[,]
                {
                    { 1, "123 Lê Lợi, Quận 1, TPHCM", "Trần Văn Hoàng", "Bạc", "0903123456", 120 },
                    { 2, "45 Điện Biên Phủ, Bình Thạnh, TPHCM", "Nguyễn Thị Kim Loan", "Vàng", "0918234567", 350 },
                    { 3, "88 Nam Kỳ Khởi Nghĩa, Quận 3, TPHCM", "Lê Minh Trí", "Chuẩn", "0977345678", 45 },
                    { 4, "102 Quang Trung, Gò Vấp, TPHCM", "Phạm Hồng Nhung", "Bạch Kim", "0988456789", 520 },
                    { 5, "15 Phan Xích Long, Phú Nhuận, TPHCM", "Võ Thành Nam", "Chuẩn", "0909567890", 80 },
                    { 6, "234 Hoàng Văn Thụ, Tân Bình, TPHCM", "Đỗ Thị Mỹ Duyên", "Bạc", "0933678901", 210 },
                    { 7, "312 Ba Tháng Hai, Quận 10, TPHCM", "Hoàng Quốc Bảo", "Chuẩn", "0944789012", 15 },
                    { 8, "56 Nguyễn Thị Thập, Quận 7, TPHCM", "Bùi Lan Hương", "Vàng", "0966890123", 410 },
                    { 9, "79 Kinh Dương Vương, Bình Tân, TPHCM", "Đặng Tuấn Kiệt", "Chuẩn", "0922901234", 95 },
                    { 10, "18 Hoàng Diệu, Quận 4, TPHCM", "Ngô Thanh Vân", "Bạch Kim", "0971012345", 650 },
                    { 11, "405 Lê Văn Khương, Quận 12, TPHCM", "Trương Đình Trọng", "Chuẩn", "0982123456", 30 },
                    { 12, "123 Long Thuận, TP. Thủ Đức, TPHCM", "Lý Mỹ Lệ", "Bạc", "0904234567", 180 },
                    { 13, "67 Lũy Bán Bích, Tân Phú, TPHCM", "Vũ Đức Thịnh", "Bạc", "0915345678", 290 },
                    { 14, "142 Phạm Thế Hiển, Quận 8, TPHCM", "Phan Bích Thủy", "Vàng", "0936456789", 480 },
                    { 15, "89 An Dương Vương, Quận 5, TPHCM", "Dương Gia Huy", "Chuẩn", "0977567890", 0 }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "FullName", "IsActive", "PasswordHash", "Role", "Username" },
                values: new object[,]
                {
                    { 1, "Phạm Hồng Gia Huy", true, "123456", "Admin", "admin" },
                    { 2, "Trần Quản Lý Quán", true, "manager@123", "Admin", "manager01" },
                    { 3, "Nguyễn Thu Ngân Chính", true, "123456", "Cashier", "cashier" },
                    { 4, "Lê Thu Ngân Ca Sáng", true, "cashier@123", "Cashier", "cashier01" },
                    { 5, "Phạm Thu Ngân Ca Chiều", true, "cashier@123", "Cashier", "cashier02" },
                    { 6, "Hoàng Thu Ngân Ca Tối", true, "cashier@123", "Cashier", "cashier03" },
                    { 7, "Vũ Pha Chế & Thu Ngân", true, "cashier@123", "Cashier", "cashier04" },
                    { 8, "Đỗ Thu Ngân Cuối Tuần", true, "cashier@123", "Cashier", "cashier05" },
                    { 9, "Ngô Thu Ngân Part-time", true, "cashier@123", "Cashier", "cashier06" },
                    { 10, "Bùi Thu Ngân Hỗ Trợ", true, "cashier@123", "Cashier", "cashier07" },
                    { 11, "Đặng Thủ Kho Nguyên Liệu", true, "wh@123", "Warehouse", "warehouse01" },
                    { 12, "Trương Thủ Kho Tạp Hóa", true, "wh@123", "Warehouse", "warehouse02" },
                    { 13, "Lý Nhân Viên Kiểm Kê", true, "wh@123", "Warehouse", "warehouse03" },
                    { 14, "Mai Nhân Viên Nhập Hàng", true, "wh@123", "Warehouse", "warehouse04" },
                    { 15, "Hồ Nhân Viên Nghỉ Việc", false, "lock@123", "Cashier", "staff_lock" }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "CashierUsername", "CreatedDate", "CustomerId", "FinalAmount", "OrderCode", "RewardPoints", "TotalItems" },
                values: new object[,]
                {
                    { 1, "cashier", new DateTime(2026, 10, 1, 8, 30, 0, 0, DateTimeKind.Unspecified), 1, 64000m, "CS20261001-001", 6, 3 },
                    { 2, "cashier01", new DateTime(2026, 10, 1, 9, 15, 0, 0, DateTimeKind.Unspecified), 2, 75000m, "CS20261001-002", 7, 3 },
                    { 3, "cashier01", new DateTime(2026, 10, 1, 10, 0, 0, 0, DateTimeKind.Unspecified), 3, 58000m, "CS20261001-003", 5, 3 },
                    { 4, "cashier02", new DateTime(2026, 10, 2, 8, 45, 0, 0, DateTimeKind.Unspecified), 4, 99000m, "CS20261002-001", 9, 3 },
                    { 5, "cashier02", new DateTime(2026, 10, 2, 11, 20, 0, 0, DateTimeKind.Unspecified), 5, 54000m, "CS20261002-002", 5, 3 },
                    { 6, "cashier03", new DateTime(2026, 10, 3, 14, 10, 0, 0, DateTimeKind.Unspecified), 6, 62000m, "CS20261003-001", 6, 3 },
                    { 7, "cashier03", new DateTime(2026, 10, 3, 16, 40, 0, 0, DateTimeKind.Unspecified), 7, 35000m, "CS20261003-002", 3, 5 },
                    { 8, "cashier04", new DateTime(2026, 10, 4, 9, 5, 0, 0, DateTimeKind.Unspecified), 8, 50000m, "CS20261004-001", 5, 2 },
                    { 9, "cashier04", new DateTime(2026, 10, 4, 13, 30, 0, 0, DateTimeKind.Unspecified), 9, 40000m, "CS20261004-002", 4, 4 },
                    { 10, "cashier05", new DateTime(2026, 10, 5, 10, 50, 0, 0, DateTimeKind.Unspecified), 10, 70000m, "CS20261005-001", 7, 2 },
                    { 11, "cashier05", new DateTime(2026, 10, 5, 17, 15, 0, 0, DateTimeKind.Unspecified), 11, 44000m, "CS20261005-002", 4, 2 },
                    { 12, "cashier06", new DateTime(2026, 10, 6, 8, 20, 0, 0, DateTimeKind.Unspecified), 12, 48000m, "CS20261006-001", 4, 3 },
                    { 13, "cashier06", new DateTime(2026, 10, 6, 15, 0, 0, 0, DateTimeKind.Unspecified), 13, 36000m, "CS20261006-002", 3, 2 },
                    { 14, "cashier07", new DateTime(2026, 10, 7, 12, 10, 0, 0, DateTimeKind.Unspecified), 14, 52000m, "CS20261007-001", 5, 2 },
                    { 15, "cashier", new DateTime(2026, 10, 7, 18, 45, 0, 0, DateTimeKind.Unspecified), 15, 36000m, "CS20261007-002", 3, 4 }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "CategoryId", "Price", "ProductName", "StockQuantity" },
                values: new object[,]
                {
                    { 1, "893850000001", 1, 22000m, "Trà Chanh Giã Tay Mật Ong 500ml", 120 },
                    { 2, "893850000002", 1, 18000m, "Trà Tắc Xí Muội Chill Store 500ml", 150 },
                    { 3, "893850000003", 1, 25000m, "Trà Đào Cam Sả Tươi 500ml", 95 },
                    { 4, "893850000004", 1, 25000m, "Trà Vải Nhiệt Đới 500ml", 18 },
                    { 5, "893850000005", 2, 28000m, "Trà Sữa Trân Châu Đường Đen 500ml", 85 },
                    { 6, "893850000006", 2, 32000m, "Trà Sữa Matcha Kem Cheese 500ml", 15 },
                    { 7, "893850000007", 3, 20000m, "Soda Việt Quất Bạc Hà 500ml", 110 },
                    { 8, "893850000008", 3, 10000m, "Nước Ngọt Coca Cola Lon 320ml", 240 },
                    { 9, "893850000009", 4, 22000m, "Cà Phê Sữa Đá Chill 330ml", 90 },
                    { 10, "893850000010", 5, 25000m, "Cá Viên Chiên Thập Cẩm Phần", 70 },
                    { 11, "893850000011", 5, 15000m, "Xúc Xích Nướng Đá Cay Cây", 140 },
                    { 12, "893850000012", 5, 22000m, "Khoai Tây Lắc Phô Mai Phần", 12 },
                    { 13, "893850000013", 6, 20000m, "Bánh Tráng Trộn Tây Ninh Bịch", 80 },
                    { 14, "893850000014", 6, 35000m, "Khô Gà Lá Chanh Hũ 100g", 65 },
                    { 15, "893850000015", 6, 16000m, "Hướng Dương Vị Dừa Gói 130g", 130 },
                    { 16, "893850000016", 7, 7000m, "Snack Oishi Tôm Cay Gói 40g", 200 },
                    { 17, "893850000017", 8, 18000m, "Bánh Quy Oreo Vani Gói 119g", 95 },
                    { 18, "893850000018", 9, 15000m, "Kẹo Dẻo Chupa Chups Gói 90g", 110 },
                    { 19, "893850000019", 10, 26000m, "Sữa Chua Uống Probi Lốc 5 Chai", 60 },
                    { 20, "893850000020", 11, 9000m, "Mì Ly Modern Lẩu Thái 65g", 180 }
                });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderDetailId", "LineTotal", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[,]
                {
                    { 1, 44000m, 1, 1, 2, 22000m },
                    { 2, 20000m, 1, 13, 1, 20000m },
                    { 3, 50000m, 2, 3, 2, 25000m },
                    { 4, 25000m, 2, 10, 1, 25000m },
                    { 5, 28000m, 3, 5, 1, 28000m },
                    { 6, 30000m, 3, 11, 2, 15000m },
                    { 7, 64000m, 4, 6, 2, 32000m },
                    { 8, 35000m, 4, 14, 1, 35000m },
                    { 9, 54000m, 5, 2, 3, 18000m },
                    { 10, 40000m, 6, 7, 2, 20000m },
                    { 11, 22000m, 6, 12, 1, 22000m },
                    { 12, 35000m, 7, 16, 5, 7000m },
                    { 13, 50000m, 8, 4, 2, 25000m },
                    { 14, 40000m, 9, 8, 4, 10000m },
                    { 15, 70000m, 10, 14, 2, 35000m },
                    { 16, 44000m, 11, 9, 2, 22000m },
                    { 17, 48000m, 12, 15, 3, 16000m },
                    { 18, 36000m, 13, 17, 2, 18000m },
                    { 19, 52000m, 14, 19, 2, 26000m },
                    { 20, 36000m, 15, 20, 4, 9000m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Categories_CategoryName",
                table: "Categories",
                column: "CategoryName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Customers_PhoneNumber",
                table: "Customers",
                column: "PhoneNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_OrderId",
                table: "OrderDetails",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_ProductId",
                table: "OrderDetails",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CustomerId",
                table: "Orders",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_OrderCode",
                table: "Orders",
                column: "OrderCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_Barcode",
                table: "Products",
                column: "Barcode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");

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
                name: "OrderDetails");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
