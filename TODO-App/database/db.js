const Database = require("better-sqlite3");
const db = new Database(require("path").join(__dirname, "todo.sqlite"));
db.pragma("journal_mode = WAL");
db.exec(`
CREATE TABLE IF NOT EXISTS tasks (
 id INTEGER PRIMARY KEY AUTOINCREMENT,
 title TEXT NOT NULL,
 description TEXT DEFAULT '',
 due_date TEXT,
 priority TEXT NOT NULL DEFAULT 'medium' CHECK(priority IN ('low','medium','high')),
 status TEXT NOT NULL DEFAULT 'todo' CHECK(status IN ('todo','doing','done')),
 created_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP,
 updated_at TEXT NOT NULL DEFAULT CURRENT_TIMESTAMP
);`);

const count = db.prepare("SELECT COUNT(*) count FROM tasks").get().count;
if (!count) {
  const date = (offset) => {
    const d = new Date(); d.setDate(d.getDate() + offset);
    return `${d.getFullYear()}-${String(d.getMonth()+1).padStart(2,"0")}-${String(d.getDate()).padStart(2,"0")}`;
  };
  const add = db.prepare("INSERT INTO tasks(title,description,due_date,priority,status) VALUES(?,?,?,?,?)");
  const seed = db.transaction(() => {
    add.run("Hoàn thiện bài tập JavaScript","Kiểm tra chức năng và sửa lỗi trước khi nộp.",date(0),"high","doing");
    add.run("Đọc tài liệu môn học","Tóm tắt nội dung quan trọng của chương đang học.",date(0),"medium","todo");
    add.run("Cập nhật GitHub","Đẩy mã nguồn và cập nhật README.",date(0),"low","done");
    add.run("Chuẩn bị thuyết trình","Hoàn thiện dàn ý và hình ảnh minh họa.",date(1),"high","todo");
    add.run("Ôn tập Node.js","Thực hành tạo server và xử lý request.",date(-1),"medium","todo");
    add.run("Lên kế hoạch tuần mới","Sắp xếp công việc theo mức độ ưu tiên.",date(3),"low","todo");
  });
  seed();
}
module.exports = db;
