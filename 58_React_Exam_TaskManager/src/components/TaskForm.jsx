import { useState } from "react";
import { PRIORITIES } from "../state/tasksReducer.js";

// Одна форма і для створення, і для редагування (initial = задача, що редагується)
export default function TaskForm({ categories, initial, onSave, onCancel }) {
    const [form, setForm] = useState(() => initial ?? {
        title: "",
        description: "",
        categoryId: categories[0]?.id ?? "",
        priority: "medium",
        dueDate: ""
    });
    const [error, setError] = useState("");

    const change = event => setForm({ ...form, [event.target.name]: event.target.value });

    function submit(event) {
        event.preventDefault();
        if (form.title.trim().length < 2) {
            setError("Назва має містити щонайменше 2 символи");
            return;
        }
        onSave({ ...form, title: form.title.trim(), description: form.description.trim() });
        if (!initial) setForm({ ...form, title: "", description: "", dueDate: "" });
        setError("");
    }

    return (
        <form className="card task-form" onSubmit={submit}>
            <h2>{initial ? "Редагування задачі" : "Нова задача"}</h2>

            <label>
                Назва
                <input name="title" value={form.title} onChange={change} placeholder="Що потрібно зробити?" autoFocus={Boolean(initial)} />
            </label>
            {error && <span className="error">{error}</span>}

            <label>
                Опис
                <textarea name="description" rows="3" value={form.description} onChange={change} />
            </label>

            <div className="row">
                <label>
                    Категорія
                    <select name="categoryId" value={form.categoryId} onChange={change}>
                        {categories.map(c => <option key={c.id} value={c.id}>{c.name}</option>)}
                    </select>
                </label>
                <label>
                    Пріоритет
                    <select name="priority" value={form.priority} onChange={change}>
                        {Object.entries(PRIORITIES).map(([value, p]) => <option key={value} value={value}>{p.label}</option>)}
                    </select>
                </label>
            </div>

            <label>
                Дедлайн
                <input type="date" name="dueDate" value={form.dueDate} onChange={change} />
            </label>

            <div className="row">
                <button className="btn" type="submit">{initial ? "Зберегти" : "Додати"}</button>
                {initial && <button className="btn btn--ghost" type="button" onClick={onCancel}>Скасувати</button>}
            </div>
        </form>
    );
}
