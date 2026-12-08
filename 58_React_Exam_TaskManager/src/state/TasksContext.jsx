import { createContext, useContext, useEffect, useReducer } from "react";
import { initialState, tasksReducer } from "./tasksReducer.js";

const STORAGE_KEY = "task-manager-state";
const TasksContext = createContext(null);

// стан відновлюється з localStorage, щоб задачі не зникали після перезавантаження
function loadState() {
    try {
        const saved = JSON.parse(localStorage.getItem(STORAGE_KEY));
        if (saved?.tasks && saved?.categories) return saved;
    } catch {
        // пошкоджені дані — починаємо з початкового стану
    }
    return initialState;
}

export function TasksProvider({ children }) {
    const [state, dispatch] = useReducer(tasksReducer, undefined, loadState);

    useEffect(() => {
        try {
            localStorage.setItem(STORAGE_KEY, JSON.stringify(state));
        } catch {
            // localStorage недоступний (приватний режим) — працюємо без збереження
        }
    }, [state]);

    return <TasksContext.Provider value={{ ...state, dispatch }}>{children}</TasksContext.Provider>;
}

export function useTasks() {
    const context = useContext(TasksContext);
    if (!context) throw new Error("useTasks має використовуватись усередині TasksProvider");
    return context;
}
