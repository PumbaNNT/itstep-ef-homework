import { PRIORITIES } from "../state/tasksReducer.js";

function dueInfo(dueDate, done) {
    if (!dueDate) return null;
    const today = new Date().toISOString().slice(0, 10);
    const label = new Date(dueDate + "T00:00:00").toLocaleDateString("uk-UA");
    if (done) return { text: label, className: "" };
    if (dueDate < today) return { text: `${label} · прострочено`, className: "due--overdue" };
    if (dueDate === today) return { text: `${label} · сьогодні`, className: "due--today" };
    return { text: label, className: "" };
}

export default function TaskItem({ task, category, isEditing, onToggle, onEdit, onDelete }) {
    const due = dueInfo(task.dueDate, task.done);

    return (
        <li className={`task ${task.done ? "task--done" : ""} ${isEditing ? "task--editing" : ""}`}>
            <input type="checkbox" checked={task.done} onChange={onToggle} aria-label="Виконано" />
            <div className="task__body">
                <div className="task__title">{task.title}</div>
                {task.description && <div className="task__description">{task.description}</div>}
                <div className="task__meta">
                    {category && (
                        <span className="chip" style={{ background: category.color + "22", color: category.color }}>
                            {category.name}
                        </span>
                    )}
                    <span className={`chip priority priority--${task.priority}`}>{PRIORITIES[task.priority].label}</span>
                    {due && <span className={`due ${due.className}`}>📅 {due.text}</span>}
                </div>
            </div>
            <div className="task__actions">
                <button className="icon-btn" onClick={onEdit} title="Редагувати">✏️</button>
                <button className="icon-btn" onClick={onDelete} title="Видалити">🗑️</button>
            </div>
        </li>
    );
}
