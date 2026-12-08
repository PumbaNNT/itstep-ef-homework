import { useState } from "react";
import { useTasks } from "../state/TasksContext.jsx";

export default function CategoriesPage() {
    const { categories, tasks, dispatch } = useTasks();
    const [name, setName] = useState("");
    const [color, setColor] = useState("#8b5cf6");
    const [error, setError] = useState("");

    function add(event) {
        event.preventDefault();
        const trimmed = name.trim();
        if (!trimmed) return setError("Введіть назву");
        if (categories.some(c => c.name.toLowerCase() === trimmed.toLowerCase())) return setError("Така категорія вже є");
        dispatch({ type: "category/add", name: trimmed, color });
        setName("");
        setError("");
    }

    return (
        <section className="categories">
            <h1>Категорії</h1>
            <form className="card row" onSubmit={add}>
                <input placeholder="Нова категорія" value={name} onChange={e => setName(e.target.value)} />
                <input type="color" value={color} onChange={e => setColor(e.target.value)} title="Колір" />
                <button className="btn">Додати</button>
            </form>
            {error && <p className="error">{error}</p>}

            <ul className="category-list">
                {categories.map(c => {
                    const count = tasks.filter(t => t.categoryId === c.id).length;
                    return (
                        <li key={c.id} className="card">
                            <span className="dot" style={{ background: c.color }} />
                            <span className="category-list__name">{c.name}</span>
                            <span className="muted">задач: {count}</span>
                            <button
                                className="icon-btn"
                                disabled={categories.length === 1}
                                title={categories.length === 1 ? "Має лишитися хоча б одна категорія" : "Видалити"}
                                onClick={() => {
                                    if (window.confirm(`Видалити категорію «${c.name}»? Її задачі перейдуть в іншу категорію.`))
                                        dispatch({ type: "category/delete", id: c.id });
                                }}
                            >
                                🗑️
                            </button>
                        </li>
                    );
                })}
            </ul>
        </section>
    );
}
