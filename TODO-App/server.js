const express = require("express");
const path = require("path");
const db = require("./database/db");
const app = express();
const PORT = process.env.PORT || 3000;

app.use(express.json());
app.use(express.static(path.join(__dirname, "public")));

const validStatuses = ["todo", "doing", "done"];
const validPriorities = ["low", "medium", "high"];
const validDate = (s) => !s || (/^\d{4}-\d{2}-\d{2}$/.test(s) && !Number.isNaN(Date.parse(s)));

function validate(body) {
  if (!body.title || typeof body.title !== "string" || !body.title.trim()) return "Tên công việc không được để trống.";
  if (body.title.trim().length > 120) return "Tên công việc tối đa 120 ký tự.";
  if (!validDate(body.due_date)) return "Ngày đến hạn không hợp lệ.";
  if (body.status && !validStatuses.includes(body.status)) return "Trạng thái không hợp lệ.";
  if (body.priority && !validPriorities.includes(body.priority)) return "Mức ưu tiên không hợp lệ.";
  return null;
}

app.get("/api/tasks", (req, res) => {
  const { date = "all", search = "", status = "all", priority = "all" } = req.query;
  const where = [], params = {};
  if (date !== "all") {
    if (!validDate(date) || !date) return res.status(400).json({ message: "Ngày lọc không hợp lệ." });
    where.push("due_date = @date"); params.date = date;
  }
  if (search.trim()) {
    where.push("(title LIKE @search OR description LIKE @search)");
    params.search = `%${search.trim()}%`;
  }
  if (status !== "all") {
    if (!validStatuses.includes(status)) return res.status(400).json({ message: "Trạng thái không hợp lệ." });
    where.push("status = @status"); params.status = status;
  }
  if (priority !== "all") {
    if (!validPriorities.includes(priority)) return res.status(400).json({ message: "Mức ưu tiên không hợp lệ." });
    where.push("priority = @priority"); params.priority = priority;
  }
  const rows = db.prepare(`
    SELECT * FROM tasks ${where.length ? "WHERE " + where.join(" AND ") : ""}
    ORDER BY CASE status WHEN 'todo' THEN 1 WHEN 'doing' THEN 2 ELSE 3 END,
    CASE priority WHEN 'high' THEN 1 WHEN 'medium' THEN 2 ELSE 3 END,
    due_date ASC, created_at DESC
  `).all(params);
  res.json(rows);
});

app.post("/api/tasks", (req, res) => {
  const error = validate(req.body);
  if (error) return res.status(400).json({ message: error });
  const { title, description = "", due_date = null, priority = "medium", status = "todo" } = req.body;
  const result = db.prepare(`
    INSERT INTO tasks (title, description, due_date, priority, status)
    VALUES (@title, @description, @due_date, @priority, @status)
  `).run({ title: title.trim(), description: String(description).trim(), due_date: due_date || null, priority, status });
  res.status(201).json(db.prepare("SELECT * FROM tasks WHERE id = ?").get(result.lastInsertRowid));
});

app.put("/api/tasks/:id", (req, res) => {
  const id = Number(req.params.id);
  const old = db.prepare("SELECT * FROM tasks WHERE id = ?").get(id);
  if (!old) return res.status(404).json({ message: "Không tìm thấy công việc." });
  const task = { ...old, ...req.body };
  const error = validate(task);
  if (error) return res.status(400).json({ message: error });
  db.prepare(`
    UPDATE tasks SET title=@title, description=@description, due_date=@due_date,
    priority=@priority, status=@status, updated_at=CURRENT_TIMESTAMP WHERE id=@id
  `).run({ id, title: task.title.trim(), description: String(task.description || "").trim(),
    due_date: task.due_date || null, priority: task.priority, status: task.status });
  res.json(db.prepare("SELECT * FROM tasks WHERE id = ?").get(id));
});

app.delete("/api/tasks/:id", (req, res) => {
  const result = db.prepare("DELETE FROM tasks WHERE id = ?").run(Number(req.params.id));
  if (!result.changes) return res.status(404).json({ message: "Không tìm thấy công việc." });
  res.json({ message: "Đã xóa công việc." });
});

app.get("/api/stats", (_req, res) => {
  const today = db.prepare(`
    SELECT COUNT(*) total,
    SUM(status='done') completed, SUM(status='todo') pending, SUM(status='doing') doing
    FROM tasks WHERE due_date = date('now','localtime')
  `).get();
  const overall = db.prepare(`
    SELECT COUNT(*) total, SUM(status='done') completed,
    SUM(due_date < date('now','localtime') AND status != 'done') overdue
    FROM tasks
  `).get();
  const weekly = db.prepare(`
    SELECT due_date day, COUNT(*) total, SUM(status='done') completed
    FROM tasks WHERE due_date >= date('now','-6 days','localtime')
    AND due_date <= date('now','localtime') GROUP BY due_date ORDER BY due_date
  `).all();
  res.json({
    today: { total: today.total || 0, completed: today.completed || 0, pending: today.pending || 0, doing: today.doing || 0 },
    overall: { total: overall.total || 0, completed: overall.completed || 0, overdue: overall.overdue || 0,
      completion_rate: overall.total ? Math.round(overall.completed / overall.total * 100) : 0 },
    weekly
  });
});

app.listen(PORT, () => console.log(`Daylist đang chạy tại http://localhost:${PORT}`));
