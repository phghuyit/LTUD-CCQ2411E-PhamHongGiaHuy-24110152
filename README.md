# 🛒 HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI (MINISUPERMARKET SYSTEM)

> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)  
> **Bài thực hành:**
> - **Buổi 1:** Xây dựng RESTful Web API (In-Memory) & Kết nối WinForms Client (CRUD)
> - **Buổi 2:** Bảo mật & Phân quyền JWT cho Web API (Backend & WinForms Client) + Validation dữ liệu Khách hàng

---

## 🏗️ 1. Mô hình Kiến trúc Hệ thống (Client - Server)
Dự án được tổ chức theo mô hình phân tầng chuẩn mực gồm 2 project độc lập trong cùng một Solution:
* **`MiniSupermarket.API` (Backend):** Dự án ASP.NET Core Web API (.NET 9.0) chịu trách nhiệm xác thực người dùng bằng **JWT Bearer Token**, phân quyền theo vai trò (`Admin`, `Cashier`), kiểm tra hợp lệ dữ liệu đầu vào bằng **Data Annotations**, và cung cấp các RESTful API CRUD (Nhóm hàng, Khách hàng).
* **`MiniSupermarket.WinForms` (Frontend Client):** Ứng dụng Windows Forms (.NET 9.0) bắt đầu từ màn hình đăng nhập (`FormLogin`), lưu token và vai trò vào `SessionManager`, tự động đính kèm `Bearer Token` vào Header khi gọi API và phân quyền trực tiếp trên giao diện.

---

## 🛠️ 2. Công nghệ & Công cụ Sử dụng
* **Ngôn ngữ lập trình:** C# (.NET 9.0)
* **Backend:** ASP.NET Core Web API, `Microsoft.AspNetCore.Authentication.JwtBearer`, `System.IdentityModel.Tokens.Jwt`, Data Annotations, LINQ
* **Frontend:** Windows Forms App (.NET 9.0), `HttpClient`, `System.Net.Http.Json`, `System.Text.Json`
* **Kiểm thử API:** Swagger UI (`Swashbuckle.AspNetCore` có nút **Authorize** hỗ trợ Bearer Token)
* **Môi trường phát triển:** Visual Studio 2022 / 2026

---

## 📂 3. Cấu trúc Solution & Các phân hệ đã hoàn thành
```text
Mini-SuperMarket-PhamHongGiaHuy/
│
├── MiniSupermarket.API/                # Dự án Backend Web API
│   ├── Model/
│   │   ├── Category.cs                 # Thực thể Nhóm hàng hóa
│   │   └── Customer.cs                 # Thực thể Khách hàng (có Data Annotations)
│   ├── Controllers/
│   │   ├── AuthController.cs           # API Đăng nhập & Cấp phát JWT Token
│   │   ├── CategoriesController.cs     # API Nhóm hàng ([Authorize], admin-dashboard, staff-pos)
│   │   └── CustomersController.cs      # API Khách hàng (Admin/Cashier; riêng DELETE chỉ Admin)
│   ├── Properties/
│   │   └── launchSettings.json         # Cấu hình cổng HTTPS 7161 & tự mở Swagger
│   └── Program.cs                      # Cấu hình JwtBearer, Swagger Authorize & Middleware
│
├── MiniSupermarket.WinForms/           # Dự án Frontend Windows Forms
│   ├── SessionManager.cs               # Lưu JwtToken, CurrentRole & ApiClientService
│   ├── FormLogin.cs                    # Giao diện Đăng nhập hệ thống
│   ├── FormCategoryManagement.cs       # Quản lý Nhóm hàng (gọi API có Bearer Token)
│   ├── FormCustomerManagement.cs       # Quản lý Khách hàng (có Token & khóa nút Xóa nếu không phải Admin)
│   └── Program.cs                      # Khởi chạy đầu tiên bằng FormLogin
│
└── README.md                           # Tài liệu mô tả và hướng dẫn kiểm thử dự án
```

---

## 🔐 4. Tài khoản kiểm thử mặc định (Buổi 2)

| Tài khoản (`Username`) | Mật khẩu (`Password`) | Vai trò (`Role`) | Quyền hạn chính |
| :--- | :--- | :--- | :--- |
| `admin` | `123456` | `Admin` | Toàn quyền: Nhóm hàng, `admin-dashboard`, `staff-pos`, Xem/Thêm/Sửa/Xóa Khách hàng |
| `cashier` | `123456` | `Cashier` | Quyền thu ngân: Nhóm hàng, `staff-pos`, Xem/Tìm kiếm/Thêm/Sửa Khách hàng (bị chặn `admin-dashboard` và Xóa Khách hàng) |

---

## 🚀 5. Hướng dẫn Chạy và Kiểm thử Dự án trên Visual Studio

### 5.1. Cách chạy đồng thời cả 2 Project trên Visual Studio (tím)
1. Mở tệp `Mini-SuperMarket-PhamHongGiaHuy.sln` bằng **Visual Studio**.
2. Nhấp chuột phải vào tên **Solution** (trên cùng) → chọn **Properties**.
3. Chọn mục **Startup Project** → tích chọn **Multiple startup projects**.
4. Thiết lập cột **Action** cho cả 2 project thành **Start**:
   * `MiniSupermarket.API` → **Start**
   * `MiniSupermarket.WinForms` → **Start**
5. Nhấn **Apply** → **OK**, sau đó nhấn **F5** để khởi chạy đồng thời Web API (tự mở Swagger UI) và giao diện WinForms (`FormLogin`).

> **Lưu ý:** Đảm bảo cổng `BaseAddress` (`https://localhost:7161/api/`) trong `SessionManager.cs`, `FormLogin.cs`, `FormCategoryManagement.cs` và `FormCustomerManagement.cs` trùng khớp với cổng HTTPS trong `MiniSupermarket.API/Properties/launchSettings.json`.

---

### 5.2. Hướng dẫn Kiểm thử Bảo mật & Phân quyền trên Swagger UI
1. **Chưa đăng nhập (`401 Unauthorized`):**
   * Chưa nhập token, thử gọi `GET /api/categories` hoặc `GET /api/customers` → API trả về **`401 Unauthorized`**.
2. **Đăng nhập lấy Token với tài khoản `cashier` (`200 OK` / `403 Forbidden`):**
   * Gọi `POST /api/auth/login` với `username = "cashier"`, `password = "123456"` → Copy chuỗi `token` trong response.
   * Bấm nút **Authorize** (biểu tượng ổ khóa ở góc phải trên Swagger UI), nhập `Bearer <chuỗi_token>` → Bấm **Authorize** → **Close**.
   * Gọi `GET /api/categories/staff-pos` → Trả về **`200 OK`**.
   * Gọi `GET /api/categories/admin-dashboard` → Trả về **`403 Forbidden`**.
   * Gọi `DELETE /api/customers/1` → Trả về **`403 Forbidden`**.
3. **Kiểm thử Data Annotations (`400 BadRequest`):**
   * Đang dùng token của `cashier` (hoặc `admin`), gọi `POST /api/customers` với dữ liệu sai ràng buộc (ví dụ: `phoneNumber = "12345"` không đủ 10 số bắt đầu bằng 0, hoặc `rewardPoints = -10`) → API trả về **`400 BadRequest`** kèm thông báo lỗi chi tiết.
4. **Đăng nhập lại bằng tài khoản `admin` (`200 OK` / `204 NoContent`):**
   * Gọi `POST /api/auth/login` với `username = "admin"`, `password = "123456"`, bấm **Authorize** → **Logout** rồi dán lại `Bearer <token_admin>`.
   * Gọi `GET /api/categories/admin-dashboard` → Trả về **`200 OK`**.
   * Gọi `DELETE /api/customers/1` → Trả về **`204 NoContent`** (xóa thành công).

---

### 5.3. Hướng dẫn Kiểm thử trên WinForms Client
1. **Đăng nhập sai:** Nhập sai tài khoản/mật khẩu trên `FormLogin` → Hiện thông báo lỗi `"Sai tài khoản hoặc mật khẩu!"`.
2. **Đăng nhập bằng `cashier` / `123456`:**
   * Hiện thông báo đăng nhập thành công với quyền `Cashier` và mở `FormCategoryManagement` (tải được danh sách Nhóm hàng, Thêm/Sửa/Xóa/Tìm kiếm bình thường vì Header đã gắn Bearer Token).
   * Bấm nút **Quản lý Khách hàng** để mở `FormCustomerManagement`:
     * Tiêu đề Form hiển thị: `Quản lý Khách hàng - Quyền hiện tại: Cashier`.
     * Danh sách khách hàng tải thành công; thực hiện được Thêm/Sửa/Tìm kiếm.
     * Nút **Xóa** bị khóa (`Enabled = false`) và đổi chữ thành **`Xóa (Chỉ Admin)`**.
3. **Đăng nhập lại bằng `admin` / `123456`:**
   * Mở `FormCustomerManagement`: Tiêu đề hiển thị `Quản lý Khách hàng - Quyền hiện tại: Admin`, nút **Xóa** hoạt động bình thường và xóa được khách hàng.

---

## 👨‍💻 6. Tác giả
* **Họ tên sinh viên:** Pham Hong Gia Huy
* **Mã sinh viên:** 2124110152 
* **Lớp học phần:** 2411CQE
