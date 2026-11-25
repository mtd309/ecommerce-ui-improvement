# Daylist — TODO App quản lý công việc cá nhân

Ứng dụng quản lý công việc cá nhân theo ngày, trạng thái và mức ưu tiên.

## Công nghệ
- Frontend: HTML5, CSS3, JavaScript thuần.
- Backend: Node.js + Express.
- Database: SQLite (`better-sqlite3`).
- Giao tiếp: REST API.

## Chức năng
- Hiển thị task có ngày đến hạn hôm nay và xem tất cả task.
- Tìm kiếm theo tên hoặc mô tả.
- Lọc theo trạng thái và mức ưu tiên.
- Thêm, sửa, xóa task; đánh dấu hoàn thành nhanh.
- Thống kê tổng task, hoàn thành, quá hạn, tỷ lệ hoàn thành.
- Biểu đồ tiến độ 7 ngày gần nhất.
- Khởi tạo dữ liệu mẫu một lần khi database còn trống.

## Cài đặt
Yêu cầu Node.js. Mở terminal tại thư mục dự án và chạy:

```bash
npm install
npm start
```

Mở http://localhost:3000. Dừng server bằng Ctrl+C.

## Cấu trúc
```text
TODO-App/
├── database/
│   ├── db.js
│   └── schema.sql
├── public/
│   ├── index.html
│   ├── styles.css
│   └── app.js
├── package.json
├── server.js
├── PROMPT_VIBE_CODE.md
└── README.md
```

## Database
Bảng `tasks`:
| Trường | Kiểu | Ý nghĩa |
|---|---|---|
| id | INTEGER PRIMARY KEY | Mã task |
| title | TEXT NOT NULL | Tên công việc |
| description | TEXT | Mô tả |
| due_date | TEXT | Ngày đến hạn YYYY-MM-DD |
| priority | TEXT | low / medium / high |
| status | TEXT | todo / doing / done |
| created_at | TEXT | Ngày tạo |
| updated_at | TEXT | Ngày cập nhật |

Database `database/todo.sqlite` được tự tạo khi chạy lần đầu.

## REST API
| Method | Endpoint | Chức năng |
|---|---|---|
| GET | `/api/tasks` | Lấy danh sách task |
| POST | `/api/tasks` | Thêm task |
| PUT | `/api/tasks/:id` | Cập nhật task |
| DELETE | `/api/tasks/:id` | Xóa task |
| GET | `/api/stats` | Lấy thống kê |

Ví dụ lọc: `/api/tasks?date=all&search=JavaScript&status=todo&priority=high`.

## Kiểm thử
1. Mở trang và xem task hôm nay.
2. Thử tìm kiếm, lọc trạng thái và mức ưu tiên.
3. Thêm task mới; kiểm tra task xuất hiện.
4. Sửa task và thay đổi trạng thái.
5. Đánh dấu hoàn thành.
6. Xóa task và xác nhận.
7. Mở Thống kê, kiểm tra chỉ số thay đổi.
8. Tải lại trang để xác nhận dữ liệu vẫn còn trong SQLite.

## GitHub
Không commit `node_modules/` và `database/todo.sqlite`. Giữ `package.json`, source code, `README.md`, `PROMPT_VIBE_CODE.md` và `database/schema.sql`.
