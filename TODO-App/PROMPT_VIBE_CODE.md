# Prompt Vibe Code — Daylist

Hãy xây dựng ứng dụng web TODO App quản lý công việc cá nhân tên Daylist. Thiết kế hiện đại, tối giản, cá tính và responsive trên máy tính/điện thoại. Dùng xanh navy, xanh sage và nền sáng; typography rõ ràng; dashboard có sidebar, điều hướng, thẻ thống kê và danh sách task.

Chức năng bắt buộc:
1. Hiển thị task có ngày đến hạn hôm nay.
2. Xem tất cả task.
3. Tìm kiếm theo tên hoặc mô tả.
4. Lọc theo trạng thái và mức ưu tiên.
5. Thêm, sửa, xóa task.
6. Đổi trạng thái nhanh bằng checkbox.
7. Trang thống kê gồm tổng task, task hoàn thành, task quá hạn, tỷ lệ hoàn thành và biểu đồ 7 ngày.
8. Có dữ liệu mẫu khi khởi chạy lần đầu.

Yêu cầu kỹ thuật:
- Frontend HTML, CSS, JavaScript thuần.
- Backend Node.js + Express, cung cấp REST API.
- Lưu dữ liệu thực tế trong SQLite, không chỉ lưu trên giao diện.
- Bảng tasks có id, title, description, due_date, priority, status, created_at, updated_at.
- Kiểm tra dữ liệu đầu vào và thông báo kết quả thao tác.
- Có README hướng dẫn cài đặt, chạy và mô tả API.

## Đối chiếu
- GUI/responsive: `public/index.html`, `public/styles.css`.
- Tương tác và CRUD: `public/app.js`.
- API/nghiệp vụ: `server.js`.
- Lưu trữ: `database/db.js`, `database/schema.sql`.
- Hướng dẫn: `README.md`.

Prompt là bản mô tả yêu cầu đầu vào; cần tự chạy thử, hiểu và kiểm tra sản phẩm trước khi nộp.
