import { BrowserRouter, NavLink, Route, Routes } from "react-router-dom";
import { TasksProvider, useTasks } from "./state/TasksContext.jsx";
import TasksPage from "./pages/TasksPage.jsx";
import StatsPage from "./pages/StatsPage.jsx";
import CategoriesPage from "./pages/CategoriesPage.jsx";

// Екзамен React: «Менеджер задач (To-Do App з прокачкою)»
//  - додавання, редагування, видалення задач;
//  - категорії та пріоритети;
//  - фільтри (виконані / активні), пошук, сортування;
//  - статистика, керування категоріями, збереження у localStorage.
// Стан: useReducer + Context API, сторінки: React Router.
export default function App() {
    return (
        <TasksProvider>
            <BrowserRouter>
                <Header />
                <main className="container">
                    <Routes>
                        <Route path="/" element={<TasksPage />} />
                        <Route path="/stats" element={<StatsPage />} />
                        <Route path="/categories" element={<CategoriesPage />} />
                        <Route path="*" element={<p className="empty">Сторінку не знайдено</p>} />
                    </Routes>
                </main>
            </BrowserRouter>
        </TasksProvider>
    );
}

function Header() {
    const { tasks } = useTasks();
    const active = tasks.filter(t => !t.done).length;
    const linkClass = ({ isActive }) => (isActive ? "nav__link nav__link--active" : "nav__link");

    return (
        <header className="header">
            <div className="container header__inner">
                <span className="logo">✅ TaskFlow</span>
                <nav className="nav">
                    <NavLink to="/" end className={linkClass}>Задачі <span className="badge">{active}</span></NavLink>
                    <NavLink to="/stats" className={linkClass}>Статистика</NavLink>
                    <NavLink to="/categories" className={linkClass}>Категорії</NavLink>
                </nav>
            </div>
        </header>
    );
}
