export const PRIORITIES = {
    high: { label: "Високий", weight: 3 },
    medium: { label: "Середній", weight: 2 },
    low: { label: "Низький", weight: 1 }
};

export const DEFAULT_CATEGORIES = [
    { id: "study", name: "Навчання", color: "#6366f1" },
    { id: "work", name: "Робота", color: "#0ea5e9" },
    { id: "home", name: "Дім", color: "#22c55e" },
    { id: "personal", name: "Особисте", color: "#f97316" }
];

const id = () => `${Date.now().toString(36)}${Math.random().toString(36).slice(2, 7)}`;

export const initialState = {
    categories: DEFAULT_CATEGORIES,
    tasks: [
        { id: "t1", title: "Захистити курсову з C++", description: "Підготувати презентацію та відповіді на питання", categoryId: "study", priority: "high", dueDate: "", done: false, createdAt: "2026-04-01T09:00:00.000Z" },
        { id: "t2", title: "Повторити React Router", description: "", categoryId: "study", priority: "medium", dueDate: "", done: true, createdAt: "2026-04-02T09:00:00.000Z" },
        { id: "t3", title: "Купити продукти", description: "Молоко, хліб, яйця", categoryId: "home", priority: "low", dueDate: "", done: false, createdAt: "2026-04-03T09:00:00.000Z" }
    ]
};

export function tasksReducer(state, action) {
    switch (action.type) {
        case "task/add":
            return {
                ...state,
                tasks: [{ ...action.task, id: id(), done: false, createdAt: new Date().toISOString() }, ...state.tasks]
            };

        case "task/update":
            return {
                ...state,
                tasks: state.tasks.map(t => t.id === action.task.id ? { ...t, ...action.task } : t)
            };

        case "task/toggle":
            return {
                ...state,
                tasks: state.tasks.map(t => t.id === action.id ? { ...t, done: !t.done } : t)
            };

        case "task/delete":
            return { ...state, tasks: state.tasks.filter(t => t.id !== action.id) };

        case "task/clearCompleted":
            return { ...state, tasks: state.tasks.filter(t => !t.done) };

        case "category/add": {
            const name = action.name.trim();
            if (!name || state.categories.some(c => c.name.toLowerCase() === name.toLowerCase())) return state;
            return { ...state, categories: [...state.categories, { id: id(), name, color: action.color }] };
        }

        case "category/delete": {
            // задачі видаленої категорії переходять у першу категорію, що лишилась
            const remaining = state.categories.filter(c => c.id !== action.id);
            if (remaining.length === 0) return state;
            return {
                categories: remaining,
                tasks: state.tasks.map(t => t.categoryId === action.id ? { ...t, categoryId: remaining[0].id } : t)
            };
        }

        default:
            return state;
    }
}
