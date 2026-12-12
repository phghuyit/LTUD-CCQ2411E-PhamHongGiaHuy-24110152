using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Model;

namespace MiniSupermarket.API.Data
{
    /// <summary>
    /// Ngữ cảnh cơ sở dữ liệu đại diện cho phiên làm việc với SQL Server
    /// Quản lý 6 thực thể và dữ liệu mồi cho hệ thống Tiệm Trà chanh & Tạp hóa vặt Chill Store
    /// </summary>
    public class SupermarketDbContext : DbContext
    {
        public SupermarketDbContext(DbContextOptions<SupermarketDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderDetail> OrderDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Chỉ mục duy nhất (Unique Index)
            modelBuilder.Entity<User>().HasIndex(u => u.Username).IsUnique();
            modelBuilder.Entity<Category>().HasIndex(c => c.CategoryName).IsUnique();
            modelBuilder.Entity<Product>().HasIndex(p => p.Barcode).IsUnique();
            modelBuilder.Entity<Customer>().HasIndex(c => c.PhoneNumber).IsUnique();
            modelBuilder.Entity<Order>().HasIndex(o => o.OrderCode).IsUnique();

            // 1. USERS (15 nhân viên Chill Store: Admin, Cashier, Warehouse & 1 tài khoản khóa)
            modelBuilder.Entity<User>().HasData(
                new User { UserId = 1, Username = "admin", PasswordHash = "123456", FullName = "Phạm Hồng Gia Huy", Role = "Admin", IsActive = true },
                new User { UserId = 2, Username = "manager01", PasswordHash = "manager@123", FullName = "Trần Quản Lý Quán", Role = "Admin", IsActive = true },
                new User { UserId = 3, Username = "cashier", PasswordHash = "123456", FullName = "Nguyễn Thu Ngân Chính", Role = "Cashier", IsActive = true },
                new User { UserId = 4, Username = "cashier01", PasswordHash = "cashier@123", FullName = "Lê Thu Ngân Ca Sáng", Role = "Cashier", IsActive = true },
                new User { UserId = 5, Username = "cashier02", PasswordHash = "cashier@123", FullName = "Phạm Thu Ngân Ca Chiều", Role = "Cashier", IsActive = true },
                new User { UserId = 6, Username = "cashier03", PasswordHash = "cashier@123", FullName = "Hoàng Thu Ngân Ca Tối", Role = "Cashier", IsActive = true },
                new User { UserId = 7, Username = "cashier04", PasswordHash = "cashier@123", FullName = "Vũ Pha Chế & Thu Ngân", Role = "Cashier", IsActive = true },
                new User { UserId = 8, Username = "cashier05", PasswordHash = "cashier@123", FullName = "Đỗ Thu Ngân Cuối Tuần", Role = "Cashier", IsActive = true },
                new User { UserId = 9, Username = "cashier06", PasswordHash = "cashier@123", FullName = "Ngô Thu Ngân Part-time", Role = "Cashier", IsActive = true },
                new User { UserId = 10, Username = "cashier07", PasswordHash = "cashier@123", FullName = "Bùi Thu Ngân Hỗ Trợ", Role = "Cashier", IsActive = true },
                new User { UserId = 11, Username = "warehouse01", PasswordHash = "wh@123", FullName = "Đặng Thủ Kho Nguyên Liệu", Role = "Warehouse", IsActive = true },
                new User { UserId = 12, Username = "warehouse02", PasswordHash = "wh@123", FullName = "Trương Thủ Kho Tạp Hóa", Role = "Warehouse", IsActive = true },
                new User { UserId = 13, Username = "warehouse03", PasswordHash = "wh@123", FullName = "Lý Nhân Viên Kiểm Kê", Role = "Warehouse", IsActive = true },
                new User { UserId = 14, Username = "warehouse04", PasswordHash = "wh@123", FullName = "Mai Nhân Viên Nhập Hàng", Role = "Warehouse", IsActive = true },
                new User { UserId = 15, Username = "staff_lock", PasswordHash = "lock@123", FullName = "Hồ Nhân Viên Nghỉ Việc", Role = "Cashier", IsActive = false }
            );

            // 2. CATEGORIES (15 nhóm hàng Chill Store - Tiệm Trà chanh & Tạp hóa vặt)
            modelBuilder.Entity<Category>().HasData(
                new Category { CategoryId = 1, CategoryName = "Trà chanh & Trà trái cây", Description = "Trà chanh giã tay, trà tắc, trà đào, trà vải tươi mát" },
                new Category { CategoryId = 2, CategoryName = "Trà sữa & Topping", Description = "Trà sữa trân châu, matcha kem cheese, topping nhà làm" },
                new Category { CategoryId = 3, CategoryName = "Nước giải khát & Soda", Description = "Soda trái cây, nước ngọt lon, nước khoáng đóng chai" },
                new Category { CategoryId = 4, CategoryName = "Cà phê & Cacao pha sẵn", Description = "Cà phê sữa đá, bạc xỉu, cacao dầm đá" },
                new Category { CategoryId = 5, CategoryName = "Đồ ăn vặt chiên rán", Description = "Cá viên chiên, xúc xích nướng đá, khoai tây lắc phô mai" },
                new Category { CategoryId = 6, CategoryName = "Bánh tráng trộn & Đồ khô", Description = "Bánh tráng trộn Tây Ninh, khô gà lá chanh, hướng dương" },
                new Category { CategoryId = 7, CategoryName = "Snack & Bim bim đóng gói", Description = "Snack khoai tây, bim bim tôm cay, bắp rang bơ" },
                new Category { CategoryId = 8, CategoryName = "Bánh ngọt & Bánh quy", Description = "Bánh quy bơ, bánh bông lan, bánh quế cuộn" },
                new Category { CategoryId = 9, CategoryName = "Kẹo & Thạch rau câu", Description = "Kẹo dẻo trái cây, kẹo ngậm bạc hà, thạch dừa" },
                new Category { CategoryId = 10, CategoryName = "Sữa & Sữa chua uống", Description = "Sữa tươi tiệt trùng, sữa chua uống men sống, sữa trái cây" },
                new Category { CategoryId = 11, CategoryName = "Mì ly & Đồ ăn nhanh", Description = "Mì ly ăn liền, miến ly, xúc xích tiệt trùng" },
                new Category { CategoryId = 12, CategoryName = "Kem & Đồ uống đá xay", Description = "Kem que trái cây, đá xay socola, yaourt đá" },
                new Category { CategoryId = 13, CategoryName = "Nguyên liệu pha chế", Description = "Trà khô ủ lạnh, siro trái cây, bột béo pha chế" },
                new Category { CategoryId = 14, CategoryName = "Tiện ích & Văn phòng phẩm nhỏ", Description = "Khăn giấy rút, bật lửa, bút bi, khẩu trang y tế" },
                new Category { CategoryId = 15, CategoryName = "Vật tư đóng gói POS", Description = "Ly nhựa nắp cầu, ống hút, túi chữ T, giấy in bill k80" }
            );

            // 3. PRODUCTS (20 mặt hàng Chill Store; các mã ProductId 4, 6, 12 có StockQuantity <= 20 để kiểm tra IsLowStock)
            modelBuilder.Entity<Product>().HasData(
                new Product { ProductId = 1, Barcode = "893850000001", ProductName = "Trà Chanh Giã Tay Mật Ong 500ml", Price = 22000m, StockQuantity = 120, CategoryId = 1 },
                new Product { ProductId = 2, Barcode = "893850000002", ProductName = "Trà Tắc Xí Muội Chill Store 500ml", Price = 18000m, StockQuantity = 150, CategoryId = 1 },
                new Product { ProductId = 3, Barcode = "893850000003", ProductName = "Trà Đào Cam Sả Tươi 500ml", Price = 25000m, StockQuantity = 95, CategoryId = 1 },
                new Product { ProductId = 4, Barcode = "893850000004", ProductName = "Trà Vải Nhiệt Đới 500ml", Price = 25000m, StockQuantity = 18, CategoryId = 1 },
                new Product { ProductId = 5, Barcode = "893850000005", ProductName = "Trà Sữa Trân Châu Đường Đen 500ml", Price = 28000m, StockQuantity = 85, CategoryId = 2 },
                new Product { ProductId = 6, Barcode = "893850000006", ProductName = "Trà Sữa Matcha Kem Cheese 500ml", Price = 32000m, StockQuantity = 15, CategoryId = 2 },
                new Product { ProductId = 7, Barcode = "893850000007", ProductName = "Soda Việt Quất Bạc Hà 500ml", Price = 20000m, StockQuantity = 110, CategoryId = 3 },
                new Product { ProductId = 8, Barcode = "893850000008", ProductName = "Nước Ngọt Coca Cola Lon 320ml", Price = 10000m, StockQuantity = 240, CategoryId = 3 },
                new Product { ProductId = 9, Barcode = "893850000009", ProductName = "Cà Phê Sữa Đá Chill 330ml", Price = 22000m, StockQuantity = 90, CategoryId = 4 },
                new Product { ProductId = 10, Barcode = "893850000010", ProductName = "Cá Viên Chiên Thập Cẩm Phần", Price = 25000m, StockQuantity = 70, CategoryId = 5 },
                new Product { ProductId = 11, Barcode = "893850000011", ProductName = "Xúc Xích Nướng Đá Cay Cây", Price = 15000m, StockQuantity = 140, CategoryId = 5 },
                new Product { ProductId = 12, Barcode = "893850000012", ProductName = "Khoai Tây Lắc Phô Mai Phần", Price = 22000m, StockQuantity = 12, CategoryId = 5 },
                new Product { ProductId = 13, Barcode = "893850000013", ProductName = "Bánh Tráng Trộn Tây Ninh Bịch", Price = 20000m, StockQuantity = 80, CategoryId = 6 },
                new Product { ProductId = 14, Barcode = "893850000014", ProductName = "Khô Gà Lá Chanh Hũ 100g", Price = 35000m, StockQuantity = 65, CategoryId = 6 },
                new Product { ProductId = 15, Barcode = "893850000015", ProductName = "Hướng Dương Vị Dừa Gói 130g", Price = 16000m, StockQuantity = 130, CategoryId = 6 },
                new Product { ProductId = 16, Barcode = "893850000016", ProductName = "Snack Oishi Tôm Cay Gói 40g", Price = 7000m, StockQuantity = 200, CategoryId = 7 },
                new Product { ProductId = 17, Barcode = "893850000017", ProductName = "Bánh Quy Oreo Vani Gói 119g", Price = 18000m, StockQuantity = 95, CategoryId = 8 },
                new Product { ProductId = 18, Barcode = "893850000018", ProductName = "Kẹo Dẻo Chupa Chups Gói 90g", Price = 15000m, StockQuantity = 110, CategoryId = 9 },
                new Product { ProductId = 19, Barcode = "893850000019", ProductName = "Sữa Chua Uống Probi Lốc 5 Chai", Price = 26000m, StockQuantity = 60, CategoryId = 10 },
                new Product { ProductId = 20, Barcode = "893850000020", ProductName = "Mì Ly Modern Lẩu Thái 65g", Price = 9000m, StockQuantity = 180, CategoryId = 11 }
            );

            // 4. CUSTOMERS (15 khách hàng thân thiết Chill Store tại TP.HCM)
            modelBuilder.Entity<Customer>().HasData(
                new Customer { CustomerId = 1, CustomerName = "Trần Văn Hoàng", PhoneNumber = "0903123456", Address = "123 Lê Lợi, Quận 1, TPHCM", RewardPoints = 120, MembershipRank = "Bạc" },
                new Customer { CustomerId = 2, CustomerName = "Nguyễn Thị Kim Loan", PhoneNumber = "0918234567", Address = "45 Điện Biên Phủ, Bình Thạnh, TPHCM", RewardPoints = 350, MembershipRank = "Vàng" },
                new Customer { CustomerId = 3, CustomerName = "Lê Minh Trí", PhoneNumber = "0977345678", Address = "88 Nam Kỳ Khởi Nghĩa, Quận 3, TPHCM", RewardPoints = 45, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 4, CustomerName = "Phạm Hồng Nhung", PhoneNumber = "0988456789", Address = "102 Quang Trung, Gò Vấp, TPHCM", RewardPoints = 520, MembershipRank = "Bạch Kim" },
                new Customer { CustomerId = 5, CustomerName = "Võ Thành Nam", PhoneNumber = "0909567890", Address = "15 Phan Xích Long, Phú Nhuận, TPHCM", RewardPoints = 80, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 6, CustomerName = "Đỗ Thị Mỹ Duyên", PhoneNumber = "0933678901", Address = "234 Hoàng Văn Thụ, Tân Bình, TPHCM", RewardPoints = 210, MembershipRank = "Bạc" },
                new Customer { CustomerId = 7, CustomerName = "Hoàng Quốc Bảo", PhoneNumber = "0944789012", Address = "312 Ba Tháng Hai, Quận 10, TPHCM", RewardPoints = 15, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 8, CustomerName = "Bùi Lan Hương", PhoneNumber = "0966890123", Address = "56 Nguyễn Thị Thập, Quận 7, TPHCM", RewardPoints = 410, MembershipRank = "Vàng" },
                new Customer { CustomerId = 9, CustomerName = "Đặng Tuấn Kiệt", PhoneNumber = "0922901234", Address = "79 Kinh Dương Vương, Bình Tân, TPHCM", RewardPoints = 95, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 10, CustomerName = "Ngô Thanh Vân", PhoneNumber = "0971012345", Address = "18 Hoàng Diệu, Quận 4, TPHCM", RewardPoints = 650, MembershipRank = "Bạch Kim" },
                new Customer { CustomerId = 11, CustomerName = "Trương Đình Trọng", PhoneNumber = "0982123456", Address = "405 Lê Văn Khương, Quận 12, TPHCM", RewardPoints = 30, MembershipRank = "Chuẩn" },
                new Customer { CustomerId = 12, CustomerName = "Lý Mỹ Lệ", PhoneNumber = "0904234567", Address = "123 Long Thuận, TP. Thủ Đức, TPHCM", RewardPoints = 180, MembershipRank = "Bạc" },
                new Customer { CustomerId = 13, CustomerName = "Vũ Đức Thịnh", PhoneNumber = "0915345678", Address = "67 Lũy Bán Bích, Tân Phú, TPHCM", RewardPoints = 290, MembershipRank = "Bạc" },
                new Customer { CustomerId = 14, CustomerName = "Phan Bích Thủy", PhoneNumber = "0936456789", Address = "142 Phạm Thế Hiển, Quận 8, TPHCM", RewardPoints = 480, MembershipRank = "Vàng" },
                new Customer { CustomerId = 15, CustomerName = "Dương Gia Huy", PhoneNumber = "0977567890", Address = "89 An Dương Vương, Quận 5, TPHCM", RewardPoints = 0, MembershipRank = "Chuẩn" }
            );

            // 5. ORDERS (15 hóa đơn bán lẻ tại quầy Chill Store)
            modelBuilder.Entity<Order>().HasData(
                new Order { OrderId = 1, OrderCode = "CS20261001-001", CreatedDate = new DateTime(2026, 10, 1, 8, 30, 0), CustomerId = 1, CashierUsername = "cashier", TotalItems = 3, FinalAmount = 64000m, RewardPoints = 6 },
                new Order { OrderId = 2, OrderCode = "CS20261001-002", CreatedDate = new DateTime(2026, 10, 1, 9, 15, 0), CustomerId = 2, CashierUsername = "cashier01", TotalItems = 3, FinalAmount = 75000m, RewardPoints = 7 },
                new Order { OrderId = 3, OrderCode = "CS20261001-003", CreatedDate = new DateTime(2026, 10, 1, 10, 0, 0), CustomerId = 3, CashierUsername = "cashier01", TotalItems = 3, FinalAmount = 58000m, RewardPoints = 5 },
                new Order { OrderId = 4, OrderCode = "CS20261002-001", CreatedDate = new DateTime(2026, 10, 2, 8, 45, 0), CustomerId = 4, CashierUsername = "cashier02", TotalItems = 3, FinalAmount = 99000m, RewardPoints = 9 },
                new Order { OrderId = 5, OrderCode = "CS20261002-002", CreatedDate = new DateTime(2026, 10, 2, 11, 20, 0), CustomerId = 5, CashierUsername = "cashier02", TotalItems = 3, FinalAmount = 54000m, RewardPoints = 5 },
                new Order { OrderId = 6, OrderCode = "CS20261003-001", CreatedDate = new DateTime(2026, 10, 3, 14, 10, 0), CustomerId = 6, CashierUsername = "cashier03", TotalItems = 3, FinalAmount = 62000m, RewardPoints = 6 },
                new Order { OrderId = 7, OrderCode = "CS20261003-002", CreatedDate = new DateTime(2026, 10, 3, 16, 40, 0), CustomerId = 7, CashierUsername = "cashier03", TotalItems = 5, FinalAmount = 35000m, RewardPoints = 3 },
                new Order { OrderId = 8, OrderCode = "CS20261004-001", CreatedDate = new DateTime(2026, 10, 4, 9, 5, 0), CustomerId = 8, CashierUsername = "cashier04", TotalItems = 2, FinalAmount = 50000m, RewardPoints = 5 },
                new Order { OrderId = 9, OrderCode = "CS20261004-002", CreatedDate = new DateTime(2026, 10, 4, 13, 30, 0), CustomerId = 9, CashierUsername = "cashier04", TotalItems = 4, FinalAmount = 40000m, RewardPoints = 4 },
                new Order { OrderId = 10, OrderCode = "CS20261005-001", CreatedDate = new DateTime(2026, 10, 5, 10, 50, 0), CustomerId = 10, CashierUsername = "cashier05", TotalItems = 2, FinalAmount = 70000m, RewardPoints = 7 },
                new Order { OrderId = 11, OrderCode = "CS20261005-002", CreatedDate = new DateTime(2026, 10, 5, 17, 15, 0), CustomerId = 11, CashierUsername = "cashier05", TotalItems = 2, FinalAmount = 44000m, RewardPoints = 4 },
                new Order { OrderId = 12, OrderCode = "CS20261006-001", CreatedDate = new DateTime(2026, 10, 6, 8, 20, 0), CustomerId = 12, CashierUsername = "cashier06", TotalItems = 3, FinalAmount = 48000m, RewardPoints = 4 },
                new Order { OrderId = 13, OrderCode = "CS20261006-002", CreatedDate = new DateTime(2026, 10, 6, 15, 0, 0), CustomerId = 13, CashierUsername = "cashier06", TotalItems = 2, FinalAmount = 36000m, RewardPoints = 3 },
                new Order { OrderId = 14, OrderCode = "CS20261007-001", CreatedDate = new DateTime(2026, 10, 7, 12, 10, 0), CustomerId = 14, CashierUsername = "cashier07", TotalItems = 2, FinalAmount = 52000m, RewardPoints = 5 },
                new Order { OrderId = 15, OrderCode = "CS20261007-002", CreatedDate = new DateTime(2026, 10, 7, 18, 45, 0), CustomerId = 15, CashierUsername = "cashier", TotalItems = 4, FinalAmount = 36000m, RewardPoints = 3 }
            );

            // 6. ORDER DETAILS (20 dòng chi tiết khớp hoàn toàn với 15 hóa đơn trên)
            modelBuilder.Entity<OrderDetail>().HasData(
                new OrderDetail { OrderDetailId = 1, OrderId = 1, ProductId = 1, Quantity = 2, UnitPrice = 22000m, LineTotal = 44000m },
                new OrderDetail { OrderDetailId = 2, OrderId = 1, ProductId = 13, Quantity = 1, UnitPrice = 20000m, LineTotal = 20000m },
                new OrderDetail { OrderDetailId = 3, OrderId = 2, ProductId = 3, Quantity = 2, UnitPrice = 25000m, LineTotal = 50000m },
                new OrderDetail { OrderDetailId = 4, OrderId = 2, ProductId = 10, Quantity = 1, UnitPrice = 25000m, LineTotal = 25000m },
                new OrderDetail { OrderDetailId = 5, OrderId = 3, ProductId = 5, Quantity = 1, UnitPrice = 28000m, LineTotal = 28000m },
                new OrderDetail { OrderDetailId = 6, OrderId = 3, ProductId = 11, Quantity = 2, UnitPrice = 15000m, LineTotal = 30000m },
                new OrderDetail { OrderDetailId = 7, OrderId = 4, ProductId = 6, Quantity = 2, UnitPrice = 32000m, LineTotal = 64000m },
                new OrderDetail { OrderDetailId = 8, OrderId = 4, ProductId = 14, Quantity = 1, UnitPrice = 35000m, LineTotal = 35000m },
                new OrderDetail { OrderDetailId = 9, OrderId = 5, ProductId = 2, Quantity = 3, UnitPrice = 18000m, LineTotal = 54000m },
                new OrderDetail { OrderDetailId = 10, OrderId = 6, ProductId = 7, Quantity = 2, UnitPrice = 20000m, LineTotal = 40000m },
                new OrderDetail { OrderDetailId = 11, OrderId = 6, ProductId = 12, Quantity = 1, UnitPrice = 22000m, LineTotal = 22000m },
                new OrderDetail { OrderDetailId = 12, OrderId = 7, ProductId = 16, Quantity = 5, UnitPrice = 7000m, LineTotal = 35000m },
                new OrderDetail { OrderDetailId = 13, OrderId = 8, ProductId = 4, Quantity = 2, UnitPrice = 25000m, LineTotal = 50000m },
                new OrderDetail { OrderDetailId = 14, OrderId = 9, ProductId = 8, Quantity = 4, UnitPrice = 10000m, LineTotal = 40000m },
                new OrderDetail { OrderDetailId = 15, OrderId = 10, ProductId = 14, Quantity = 2, UnitPrice = 35000m, LineTotal = 70000m },
                new OrderDetail { OrderDetailId = 16, OrderId = 11, ProductId = 9, Quantity = 2, UnitPrice = 22000m, LineTotal = 44000m },
                new OrderDetail { OrderDetailId = 17, OrderId = 12, ProductId = 15, Quantity = 3, UnitPrice = 16000m, LineTotal = 48000m },
                new OrderDetail { OrderDetailId = 18, OrderId = 13, ProductId = 17, Quantity = 2, UnitPrice = 18000m, LineTotal = 36000m },
                new OrderDetail { OrderDetailId = 19, OrderId = 14, ProductId = 19, Quantity = 2, UnitPrice = 26000m, LineTotal = 52000m },
                new OrderDetail { OrderDetailId = 20, OrderId = 15, ProductId = 20, Quantity = 4, UnitPrice = 9000m, LineTotal = 36000m }
            );
        }
    }
}
