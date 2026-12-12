# 🍋 CHILL STORE — HỆ THỐNG QUẢN LÝ TIỆM TRÀ CHANH & TẠP HÓA VẶT (MINISUPERMARKET SYSTEM)

> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)  
> **Đề tài cá nhân:** Xây dựng Ứng dụng Quản lý Cửa hàng Bán lẻ kết nối WinForms với Web API qua HttpClient — **Tiệm Trà chanh & Tạp hóa vặt Chill Store**  
> **Tiến độ thực hành:**
> - **Buổi 1:** Xây dựng RESTful Web API (In-Memory) & Kết nối WinForms Client (CRUD)
> - **Buổi 2:** Bảo mật & Phân quyền JWT cho Web API (Backend & WinForms Client) + Validation dữ liệu Khách hàng
> - **Buổi 3 & Phụ lục:** Tích hợp **SQL Server** & **Entity Framework Core Code-First** (6 bảng chuẩn 3NF, Data Seeding ≥ 15 dòng/bảng theo chủ đề Chill Store, Migrations & API `async`/`await`)

---

## 🏗️ 1. Mô hình Kiến trúc Hệ thống (Client - Server + SQL Server)
Dự án gồm 2 project độc lập trong cùng một Solution kết nối cơ sở dữ liệu quan hệ SQL Server Express (`.\SQLEXPRESS`):
* **`MiniSupermarket.API` (Backend):** ASP.NET Core Web API (.NET 9.0) sử dụng **EF Core 9 (`SupermarketDbContext`)** làm việc với SQL Server (`ChillStore_PhamHongGiaHuy_Db`), kết hợp xác thực **JWT Bearer Token** truy vấn trực tiếp bảng `Users`, phân quyền theo vai trò (`Admin`, `Cashier`, `Warehouse`), kiểm tra hợp lệ bằng **Data Annotations**, và cung cấp RESTful API bất đồng bộ (`async`/`await`).
* **`MiniSupermarket.WinForms` (Frontend Client):** Ứng dụng Windows Forms (.NET 9.0) khởi chạy từ `FormLogin`, lưu Token & Role vào `SessionManager`, tự động đính kèm `Bearer Token` vào Header khi gọi API và phân quyền giao diện (`Admin` mới được xóa khách hàng).

---

## 🛠️ 2. Công nghệ & Công cụ Sử dụng
* **Ngôn ngữ lập trình:** C# (.NET 9.0)
* **Backend & ORM:** ASP.NET Core Web API, Entity Framework Core (`SqlServer`, `Tools`, `Design` 9.0.4), `JwtBearer`, LINQ `async`/`await`
* **Cơ sở dữ liệu:** Microsoft SQL Server 2022 Express (`.\SQLEXPRESS`, Database `ChillStore_PhamHongGiaHuy_Db`)
* **Frontend:** Windows Forms App (.NET 9.0), `HttpClient`, `System.Net.Http.Json`, `System.Text.Json`
* **Kiểm thử:** Swagger UI (`Swashbuckle.AspNetCore` có nút **Authorize**), SQL Server Management Studio (SSMS)

---

## 🗄️ 3. Mô hình 6 Thực thể (3NF) & Data Seeding Chill Store (Buổi 3 + Phụ lục)

| Bảng SQL Server | Model C# | Số dòng Seed | Nội dung dữ liệu mẫu (Chủ đề Chill Store) |
| :--- | :--- | :---: | :--- |
| `Users` | `User.cs` | **15** | Tài khoản nhân viên `Admin`, `Cashier`, `Warehouse` (kèm `staff_lock` bị khóa `IsActive = false`) |
| `Categories` | `Category.cs` | **15** | 15 nhóm hàng: Trà chanh & Trà trái cây, Trà sữa & Topping, Soda, Đồ ăn vặt chiên rán, Bánh tráng trộn, Snack,... |
| `Products` | `Product.cs` | **20** | 20 sản phẩm đặc trưng Chill Store kèm thuộc tính `[NotMapped] IsLowStock` (`StockQuantity <= 20`) |
| `Customers` | `Customer.cs` | **15** | 15 khách hàng thân thiết kèm SĐT duy nhất, điểm thưởng và hạng thẻ (`Chuẩn`, `Bạc`, `Vàng`, `Bạch Kim`) |
| `Orders` | `Order.cs` | **15** | 15 hóa đơn bán lẻ tại quầy (`CS20261001-001` ... `CS20261007-002`) |
| `OrderDetails` | `OrderDetail.cs` | **20** | 20 dòng chi tiết mặt hàng khớp số lượng và tổng tiền của 15 hóa đơn |

### Cấu trúc thư mục cập nhật
```text
Mini-SuperMarket-PhamHongGiaHuy/
│
├── MiniSupermarket.API/
│   ├── Data/
│   │   └── SupermarketDbContext.cs       # DbContext 6 bảng, Unique Index & Data Seeding Chill Store
│   ├── Migrations/
│   │   └── ...InitFullDatabaseWithSeedData.cs
│   ├── Model/
│   │   ├── User.cs
│   │   ├── Category.cs                   # Đổi khóa chính thành CategoryId + quan hệ Products
│   │   ├── Product.cs                    # Có IsLowStock (StockQuantity <= 20)
│   │   ├── Customer.cs
│   │   ├── Order.cs
│   │   └── OrderDetail.cs
│   ├── Controllers/
│   │   ├── AuthController.cs             # Đăng nhập truy vấn SQL Server bảng Users + cấp JWT
│   │   ├── CategoriesController.cs       # EF Core async/await + [Authorize] + admin-dashboard / staff-pos
│   │   ├── CustomersController.cs        # EF Core async/await + [Authorize(Roles = "Admin,Cashier")] + DELETE Admin
│   │   └── ProductsController.cs         # GET /api/products & GET /api/products/with-category (.Include)
│   ├── appsettings.json                  # ConnectionStrings:DefaultConnection -> .\SQLEXPRESS
│   └── Program.cs                        # Đăng ký DbContext + JWT Bearer + Swagger Authorize
│
├── MiniSupermarket.WinForms/
│   ├── SessionManager.cs
│   ├── FormLogin.cs
│   ├── FormCategoryManagement.cs         # Cập nhật dùng CategoryId khớp Backend
│   ├── FormCustomerManagement.cs
│   └── Program.cs
│
└── README.md
```

---

## 🔐 4. Tài khoản kiểm thử (Seeded trong SQL Server bảng `Users`)

| Tài khoản (`Username`) | Mật khẩu (`Password`) | Vai trò (`Role`) | Trạng thái | Quyền hạn chính |
| :--- | :--- | :--- | :---: | :--- |
| `admin` | `123456` | `Admin` | Hoạt động | Toàn quyền: Nhóm hàng, Sản phẩm, `admin-dashboard`, `staff-pos`, Xem/Thêm/Sửa/Xóa Khách hàng |
| `cashier` | `123456` | `Cashier` | Hoạt động | Quyền thu ngân: Nhóm hàng, Sản phẩm, `staff-pos`, Xem/Tìm/Thêm/Sửa Khách hàng (bị chặn `admin-dashboard` & Xóa Khách hàng) |
| `staff_lock` | `lock@123` | `Cashier` | Đã khóa (`IsActive = false`) | Đăng nhập bị từ chối (`401 Unauthorized`) |

---

## ⚙️ 5. Lệnh EF Core Migration & Chuỗi kết nối

Chuỗi kết nối mặc định trong `MiniSupermarket.API/appsettings.json`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.\\SQLEXPRESS;Database=ChillStore_PhamHongGiaHuy_Db;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True;"
}
```

Lệnh tạo Migration & cập nhật CSDL (CLI):
```powershell
dotnet ef migrations add InitFullDatabaseWithSeedData --project MiniSupermarket.API
dotnet ef database update --project MiniSupermarket.API
```

---

## 🚀 6. Hướng dẫn Chạy và Kiểm thử Dự án

### 6.1. Chạy đồng thời Backend API & WinForms trên Visual Studio
1. Mở `Mini-SuperMarket-PhamHongGiaHuy.sln` bằng **Visual Studio**.
2. Chuột phải vào **Solution** → **Properties** → **Multiple startup projects** → đặt **Start** cho cả `MiniSupermarket.API` và `MiniSupermarket.WinForms`.
3. Nhấn **F5** để khởi chạy đồng thời Swagger UI (`https://localhost:7161/swagger`) và `FormLogin`.

### 6.2. Kiểm thử Bảo mật, EF Core & Tính bền vững dữ liệu
* **Swagger UI:**
  1. Gọi `POST /api/auth/login` với `admin`/`123456` hoặc `cashier`/`123456` → copy `token` → bấm **Authorize** và nhập `Bearer <token>`.
  2. Kiểm tra `GET /api/categories` (15 danh mục Chill Store), `GET /api/customers` (15 khách hàng), và `GET /api/products/with-category` (20 sản phẩm kèm `categoryName` và `isLowStock`).
  3. Kiểm tra phân quyền: `cashier` gọi `GET /api/categories/admin-dashboard` hoặc `DELETE /api/customers/1` nhận `403 Forbidden`; `admin` thực hiện thành công.
* **WinForms Client & Độ bền SQL Server:**
  1. Đăng nhập trên `FormLogin`, thêm/sửa nhóm hàng trên `FormCategoryManagement` hoặc khách hàng trên `FormCustomerManagement`.
  2. Tắt cả WinForms lẫn Backend API rồi mở lại → dữ liệu vừa thao tác vẫn còn nguyên vẹn và đối soát khớp trong SSMS (`ChillStore_PhamHongGiaHuy_Db`).

---

## 👨‍💻 7. Tác giả
* **Họ tên sinh viên:** Pham Hong Gia Huy
* **Mã sinh viên:** 2124110152
* **Lớp học phần:** 2411CQE
