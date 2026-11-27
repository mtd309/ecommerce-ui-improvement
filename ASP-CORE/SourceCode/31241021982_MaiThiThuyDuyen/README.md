# BLACKCAT — ASP.NET Core MVC

**Sinh viên:** Mai Thị Thùy Duyên  
**MSSV:** 31241021982  
**Project:** `31241021982_MaiThiThuyDuyen`  
**Framework:** .NET 10 / ASP.NET Core MVC / Entity Framework Core / SQL Server

## Chức năng hiện có
- Đăng ký, đăng nhập bằng ASP.NET Core Identity.
- CRUD sản phẩm (Movie) và quản lý thể loại (Genre).
- Upload ảnh sản phẩm vào `wwwroot/images`; dùng ảnh mặc định nếu không upload.
- Giỏ hàng lưu trong Session: thêm, đổi số lượng, xóa, tính tổng.
- Checkout: kiểm tra thông tin giao hàng, lưu đơn hàng và chi tiết đơn hàng vào database.
- Giao diện BLACKCAT responsive cơ bản.

## Cấu trúc
- `SourceCode/31241021982_MaiThiThuyDuyen`: mã nguồn ứng dụng.
- `Report/`: nơi lưu báo cáo Word và ảnh minh chứng thực tế.

## Chạy local
1. Cài .NET 10 SDK và SQL Server/LocalDB.
2. Mở thư mục project trong VS Code.
3. Cấu hình `ConnectionStrings:DefaultConnection` trong `appsettings.json`.
4. Chạy:
   ```bash
   dotnet restore
   dotnet tool install --global dotnet-ef --version 10.0.*
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   dotnet run
   ```
5. Mở URL `https://localhost:xxxx` hoặc `http://localhost:xxxx` được in trong Terminal.

## Dùng SQL Server Somee
Thay `DefaultConnection` bằng connection string lấy từ Somee và thêm `;TrustServerCertificate=True`. Không commit connection string thật lên GitHub. Có thể dùng User Secrets hoặc biến môi trường khi chạy thật.

## Dữ liệu mẫu
Sau khi tạo database, vào `/Genres` tạo ít nhất 3 thể loại; vào `/Movies/Create` tạo ít nhất 5 sản phẩm và upload hình ảnh thực tế theo yêu cầu bài.

## Lưu ý quan trọng
- `appsettings.json` trong gói này dùng LocalDB làm mặc định, không chứa mật khẩu Somee hay Gmail.
- Chưa có migrations được sinh sẵn vì migration cần chạy với môi trường SDK/database thực tế của người học.
- Chưa có ảnh minh chứng giả. Hãy chụp ảnh trực tiếp từ máy sau khi chạy từng chức năng.
- Email SMTP và publish hosting là các bước có thể cấu hình sau; không đưa App Password lên GitHub.
