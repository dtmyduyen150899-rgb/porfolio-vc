# Bài Tập Cá Nhân – Phát Triển Ứng Dụng Web với ASP.NET Core MVC

- **Sinh viên:** Đinh Thị Mỹ Duyên
- **MSSV:** 89244020101
- **Học phần:** Phát triển ứng dụng TMĐT – UEH
- **Giảng viên hướng dẫn:** TS. Nguyễn Mạnh Tuấn (`tuannm@ueh.edu.vn`)

## 1. Mô tả dự án
Website thương mại điện tử / quản lý danh mục sản phẩm (phim) xây dựng theo mô hình ASP.NET Core MVC, hỗ trợ quản lý thể loại và sản phẩm, tải ảnh minh họa, giỏ hàng lưu bằng Session, đặt hàng (Checkout) và kết nối cơ sở dữ liệu SQL Server (có thể triển khai lên Somee).

## 2. Công nghệ sử dụng
- **Framework & Ngôn ngữ:** ASP.NET Core MVC (.NET 10 SDK theo hướng dẫn môn học), C#
- **Cơ sở dữ liệu & ORM:** SQL Server (MS SQL trên Somee), Entity Framework Core, ASP.NET Core Identity
- **Giao diện:** Razor Views, HTML5, CSS3, Bootstrap
- **Công cụ:** VS Code / Visual Studio, SQL Server Management Studio (SSMS), Git & GitHub

## 3. Chức năng chính
- **Xác thực người dùng:** Đăng ký, xác nhận và đăng nhập tài khoản bằng ASP.NET Core Identity.
- **Quản lý thể loại & sản phẩm:** Thêm, xem, sửa, xóa `Genres` và `Movies`, kiểm tra dữ liệu (ngày phát hành, giá, xếp hạng, thể loại) và lọc theo thể loại
- **Upload & hiển thị hình ảnh:** Lưu ảnh vào `wwwroot/images/`, dùng ảnh mặc định (`the-next-game.jpg`) và giữ ảnh cũ khi chỉnh sửa nếu không chọn ảnh mới
- **Giỏ hàng (Session):** Thêm/xóa sản phẩm, hiển thị tóm tắt giỏ hàng trên thanh điều hướng và tính tổng tiền
- **Checkout:** Nhập thông tin giao hàng (`ShippingDetail`), lưu `HoaDon` và `ChiTietHoaDon`, thử gửi email xác nhận qua SMTP/App Password và xóa Session giỏ hàng

## 4. Cấu trúc thư mục
```text
ASP-CORE/
├── README.md
├── SourceCode/
│   ├── Areas/
│   ├── Controllers/
│   ├── Data/
│   ├── Extension/
│   ├── Migrations/
│   ├── Models/
│   ├── Properties/
│   ├── Validation/
│   ├── Views/
│   ├── wwwroot/
│   ├── Program.cs
│   ├── 89244020101_DinhThiMyDuyen.csproj
│   └── appsettings.example.json
└── Report/
    ├── BaiTap_CaNhan_ASP_CORE_LMS.docx
    └── images/
