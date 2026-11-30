# BLACKCAT — Fashion Store

Bài tập cá nhân môn Phát triển ứng dụng: xây dựng website thương mại điện tử thời trang theo mô hình ASP.NET Core MVC, với phong cách Dark/Y2K.

## Thông tin sinh viên

| Nội dung | Thông tin |
| --- | --- |
| Họ và tên | Mai Thị Thùy Duyên |
| MSSV | 31241021982 |
| Project | `31241021982_MaiThiThuyDuyen` |

## Công nghệ

- .NET 10, ASP.NET Core MVC, Razor.
- Entity Framework Core, SQL Server.
- ASP.NET Core Identity, Session.
- Git/GitHub; môi trường triển khai dự kiến: Somee.

## Chức năng

Theo tài liệu mã nguồn hiện tại:

- Đăng ký, đăng nhập.
- Quản lý sản phẩm (Movie) và thể loại (Genre): CRUD.
- Upload ảnh sản phẩm, sử dụng ảnh mặc định khi không có ảnh.
- Giỏ hàng: thêm, cập nhật số lượng, xóa và tính tổng.
- Checkout: kiểm tra thông tin giao hàng, lưu đơn hàng và chi tiết đơn hàng.
- Giao diện BLACKCAT responsive cơ bản.

## Cấu trúc bài nộp

| Đường dẫn | Nội dung |
| --- | --- |
| [SourceCode](SourceCode/31241021982_MaiThiThuyDuyen/) | Mã nguồn ứng dụng |
| [Report](Report/) | Báo cáo Word và ảnh minh chứng |
| [Hướng dẫn kỹ thuật](SourceCode/31241021982_MaiThiThuyDuyen/README.md) | Cấu hình và lưu ý khi chạy |

## Hướng dẫn chạy local

Yêu cầu: .NET 10 SDK, SQL Server hoặc SQL Server LocalDB trên Windows.

```bash
git clone https://github.com/mtd309/ecommerce-ui-improvement.git
cd ecommerce-ui-improvement/ASP-CORE/SourceCode/31241021982_MaiThiThuyDuyen
dotnet restore
dotnet build
```

Cài EF Core CLI nếu chưa có:

```bash
dotnet tool install --global dotnet-ef --version 10.0.0
```

Cấu hình connection string `DefaultConnection` phù hợp với SQL Server đang sử dụng. Nếu dự án chưa có migration, chạy:

```bash
dotnet ef migrations add InitialCreate
```

Sau đó:

```bash
dotnet ef database update
dotnet run
```

Mở địa chỉ được hiển thị tại dòng `Now listening on` trong terminal.

## Dữ liệu và kiểm thử

- Tạo tối thiểu 3 thể loại tại `/Genres`.
- Tạo tối thiểu 5 sản phẩm tại `/Movies/Create`, kèm hình ảnh.
- Kiểm tra CRUD, upload ảnh, đăng nhập, giỏ hàng và checkout.
- Đối chiếu đơn hàng với dữ liệu trong SQL Server.
- Chụp ảnh minh chứng thực tế để bổ sung vào báo cáo.

## Triển khai Somee và bảo mật

Cấu hình SQL Server Somee bằng connection string được cấp; thiết lập `TrustServerCertificate=True` nếu môi trường yêu cầu. Tạo bản publish bằng:

```bash
dotnet publish -c Release -o publish
```

Đưa nội dung thư mục publish lên hosting tương thích .NET 10 và cấu hình database. Không công khai mật khẩu, connection string thật hoặc SMTP App Password; sử dụng User Secrets khi phát triển hoặc cấu hình môi trường khi triển khai.

## Trạng thái xác minh

Danh sách chức năng trên dựa vào tài liệu mã nguồn hiện có. Việc chạy ứng dụng, số lượng dữ liệu thực tế, gửi email SMTP, hosting Somee và tính đầy đủ của báo cáo cần được kiểm thử trực tiếp trước khi xác nhận hoàn thành.
