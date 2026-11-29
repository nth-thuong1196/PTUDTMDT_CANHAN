CineNest - Website Xem & Đặt Vé Xem Phim Trực Tuyến

Bài tập cá nhân học phần: Phát triển ứng dụng Thương mại điện tử
Sinh viên thực hiện: Nguyễn Thị Hoài Thương - MSSV: 31241026283
Trường: Đại học Kinh tế TP. Hồ Chí Minh (UEH)

1. Mục tiêu website

Website CineNest là hệ thống xem và quản lý phim điện ảnh trực tuyến, cung cấp trải nghiệm hiện đại, đồng bộ và trực quan cho khách hàng; đồng thời cung cấp trang quản trị bảo mật cho Admin quản lý danh mục và kho phim.

2. Công nghệ sử dụng
Backend: ASP.NET Core 10.0 MVC, C#
ORM / Database: Entity Framework Core, Microsoft SQL Server / SQLite
Xác thực & Phân quyền: ASP.NET Core Identity & Roles (Admin, Customer)
Frontend: HTML5, CSS3, JavaScript, Bootstrap 5 (Giao diện chuẩn Responsive Mobile/PC)
Quản lý phiên & Giỏ hàng: Cookie-based Session, ClaimsPrincipal
3. Các chức năng chính
Khách hàng (Customer & Guest):
Trang chủ: Hero banner điện ảnh, danh sách phim nổi bật (đánh giá cao), thể loại phim, phim mới cập nhật.
Danh sách phim: Tìm kiếm theo tên, lọc theo thể loại, phân trang, giao diện card phim căn đều chuẩn responsive.
Chi tiết phim: Xem thông tin, giá bán, điểm đánh giá, tóm tắt nội dung.
Giỏ hàng: Xem giỏ hàng nhanh từ thanh menu, thêm phim vào giỏ, điều chỉnh số lượng và thanh toán.
Tài khoản: Đăng ký nhận tự động quyền Khách hàng, đăng nhập, huy hiệu phân quyền trên thanh điều hướng.
Quản trị viên (Admin):
Phân quyền bảo mật: Bảo vệ bởi role [Authorize(Roles = "Admin")]. Khách hàng cố tình gõ link sẽ bị từ chối truy cập (Access Denied).
Quản lý thể loại (Genres): Xem danh sách, thêm, sửa, xóa thể loại phim.
Quản lý phim (Movies): Thêm phim mới (upload poster), sửa chi tiết phim, xóa phim.
4. Cấu trúc thư mục
ASP-CORE/
├── README.md               # Tài liệu hướng dẫn đồ án
├── Report/                 # Báo cáo cá nhân & ảnh chụp màn hình minh chứng
│   ├── BaiTap_CaNhan_ASP_CORE_LMS.docx
│   └── images/
└── SourceCode/             # Mã nguồn dự án ASP.NET Core MVC
5. Hướng dẫn cài đặt và chạy ứng dụng
Yêu cầu môi trường:
.NET SDK 10.0
SQL Server hoặc LocalDB
Bước 1: Khôi phục cấu hình CSDL
Vào thư mục SourceCode/
Tạo file appsettings.json từ file mẫu appsettings.example.json:
bash
cp appsettings.example.json appsettings.json
Mở file appsettings.json và điền chuỗi kết nối SQL Server của bạn.
Bước 2: Khôi phục package và Cập nhật Database

Mở Terminal tại thư mục SourceCode/ và chạy các lệnh sau:

bash
# Khôi phục các thư viện NuGet
dotnet restore
# Cập nhật cơ sở dữ liệu tự động từ Migrations
dotnet ef database update
Bước 3: Chạy dự án
bash
dotnet run
