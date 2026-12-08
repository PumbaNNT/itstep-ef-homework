import { useMemo, useState } from "react";
import { useTasks } from "../state/TasksContext.jsx";
import { PRIORITIES } from "../state/tasksReducer.js";
import TaskForm from "../components/TaskForm.jsx";
import TaskItem from "../components/TaskItem.jsx";
import Filters from "../components/Filters.jsx";

const initialFilters = { status: "all", categoryId: "all", priority: "all", search: "", sort: "created" };

export default function TasksPage() {
    const { tasks, categories, dispatch } = useTasks();
    const [filters, setFilters] = useState(initialFilters);
    const [editing, setEditing] = useState(null); // задача, що редагується

    const visible = useMemo(() => {
        const query = filters.search.trim().toLowerCase();
        const list = tasks.filter(t =>
            (filters.status === "all" || (filters.status === "done" ? t.done : !t.done)) &&
            (filters.categoryId === "all" || t.categoryId === filters.categoryId) &&
            (filters.priority === "all" || t.priority === filters.priority) &&
            (!query || t.title.toLowerCase().includes(query) || t.description.toLowerCase().includes(query)));

        const sorters = {
            created: (a, b) => b.createdAt.localeCompare(a.createdAt),
            priority: (a, b) => PRIORITIES[b.priority].weight - PRIORITIES[a.priority].weight,
            due: (a, b) => (a.dueDate || "9999").localeCompare(b.dueDate || "9999"),
            title: (a, b) => a.title.localeCompare(b.title, "uk")
        };
        return [...list].sort(sorters[filters.sort]);
    }, [tasks, filters]);

    function handleSave(task) {
        dispatch(task.id ? { type: "task/update", task } : { type: "task/add", task });
        setEditing(null);
    }

    const doneCount = tasks.filter(t => t.done).length;

    return (
        <div className="tasks-layout">
            <section>
                <TaskForm
                    key={editing?.id ?? "new"}
                    categories={categories}
                    initial={editing}
                    onSave={handleSave}
                    onCancel={() => setEditing(null)}
                />
            </section>

            <section>
                <Filters filters={filters} categories={categories} onChange={setFilters} onReset={() => setFilters(initialFilters)} />

                <div className="list-header">
                    <span>Показано {visible.length} з {tasks.length}</span>
                    {doneCount > 0 && (
                        <button className="btn btn--ghost btn--small" onClick={() => dispatch({ type: "task/clearCompleted" })}>
                            Видалити виконані ({doneCount})
                        </button>
                    )}
                </div>

                {visible.length === 0 ? (
                    <p className="empty">Задач не знайдено 🎉</p>
                ) : (
                    <ul className="task-list">
                        {visible.map(task => (
                            <TaskItem
                                key={task.id}
                                task={task}
                                category={categories.find(c => c.id === task.categoryId)}
                                isEditing={editing?.id === task.id}
                                onToggle={() => dispatch({ type: "task/toggle", id: task.id })}
                                onEdit={() => setEditing(task)}
                                onDelete={() => {
                                    if (window.confirm(`Видалити задачу «${task.title}»?`)) {
                                        dispatch({ type: "task/delete", id: task.id });
                                        if (editing?.id === task.id) setEditing(null);
                                    }
                                }}
                            />
                        ))}
                    </ul>
                )}
            </section>
        </div>
    );
}
