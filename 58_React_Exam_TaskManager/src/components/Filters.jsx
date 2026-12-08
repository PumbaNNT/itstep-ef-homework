import { PRIORITIES } from "../state/tasksReducer.js";

const statuses = [
    { value: "all", label: "Усі" },
    { value: "active", label: "Активні" },
    { value: "done", label: "Виконані" }
];

export default function Filters({ filters, categories, onChange, onReset }) {
    const set = (name, value) => onChange({ ...filters, [name]: value });

    return (
        <div className="card filters">
            <div className="segmented">
                {statuses.map(s => (
                    <button
                        key={s.value}
                        className={filters.status === s.value ? "active" : ""}
                        onClick={() => set("status", s.value)}
                    >
                        {s.label}
                    </button>
                ))}
            </div>

            <input
                className="search"
                placeholder="🔍 Пошук задач"
                value={filters.search}
                onChange={e => set("search", e.target.value)}
            />

            <div className="row">
                <select value={filters.categoryId} onChange={e => set("categoryId", e.target.value)}>
                    <option value="all">Усі категорії</option>
                    {categories.map(c => <option key={c.id} value={c.id}>{c.name}</option>)}
                </select>
                <select value={filters.priority} onChange={e => set("priority", e.target.value)}>
                    <option value="all">Будь-який пріоритет</option>
                    {Object.entries(PRIORITIES).map(([value, p]) => <option key={value} value={value}>{p.label}</option>)}
                </select>
                <select value={filters.sort} onChange={e => set("sort", e.target.value)}>
                    <option value="created">Спочатку нові</option>
                    <option value="priority">За пріоритетом</option>
                    <option value="due">За дедлайном</option>
                    <option value="title">За назвою</option>
                </select>
                <button className="btn btn--ghost btn--small" onClick={onReset}>Скинути</button>
            </div>
        </div>
    );
}
