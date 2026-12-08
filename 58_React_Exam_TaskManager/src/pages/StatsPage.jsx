import { useTasks } from "../state/TasksContext.jsx";
import { PRIORITIES } from "../state/tasksReducer.js";

export default function StatsPage() {
    const { tasks, categories } = useTasks();
    const done = tasks.filter(t => t.done).length;
    const percent = tasks.length ? Math.round(done * 100 / tasks.length) : 0;
    const today = new Date().toISOString().slice(0, 10);
    const overdue = tasks.filter(t => !t.done && t.dueDate && t.dueDate < today).length;

    return (
        <section>
            <h1>Статистика</h1>
            <div className="stats-grid">
                <Stat label="Усього задач" value={tasks.length} />
                <Stat label="Виконано" value={done} />
                <Stat label="Активні" value={tasks.length - done} />
                <Stat label="Прострочені" value={overdue} accent={overdue > 0} />
            </div>

            <div className="card">
                <h3>Загальний прогрес: {percent}%</h3>
                <div className="progress"><div className="progress__bar" style={{ width: `${percent}%` }} /></div>
            </div>

            <div className="two-cols">
                <div className="card">
                    <h3>За категоріями</h3>
                    {categories.map(c => {
                        const list = tasks.filter(t => t.categoryId === c.id);
                        const ready = list.filter(t => t.done).length;
                        return (
                            <div className="stat-row" key={c.id}>
                                <span className="chip" style={{ background: c.color + "22", color: c.color }}>{c.name}</span>
                                <span>{ready} / {list.length}</span>
                            </div>
                        );
                    })}
                </div>
                <div className="card">
                    <h3>Активні за пріоритетом</h3>
                    {Object.entries(PRIORITIES).map(([key, p]) => (
                        <div className="stat-row" key={key}>
                            <span className={`chip priority priority--${key}`}>{p.label}</span>
                            <span>{tasks.filter(t => !t.done && t.priority === key).length}</span>
                        </div>
                    ))}
                </div>
            </div>
        </section>
    );
}

function Stat({ label, value, accent }) {
    return (
        <div className={`card stat ${accent ? "stat--accent" : ""}`}>
            <div className="stat__value">{value}</div>
            <div className="stat__label">{label}</div>
        </div>
    );
}
