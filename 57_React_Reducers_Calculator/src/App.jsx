import { useEffect, useReducer } from "react";
import { ACTIONS, calculatorReducer, format, initialState } from "./calculatorReducer.js";
import Display from "./components/Display.jsx";
import Keypad from "./components/Keypad.jsx";
import History from "./components/History.jsx";

// Практичне завдання 11.1, завдання 2: калькулятор зі стандартними функціями.
// Стан зберігається в useReducer, компоненти лише надсилають дії (dispatch).
export default function App() {
    const [state, dispatch] = useReducer(calculatorReducer, initialState);

    // керування з клавіатури
    useEffect(() => {
        const keyMap = { "+": "+", "-": "−", "*": "×", "/": "÷" };

        function onKeyDown(event) {
            const { key } = event;
            if (/^\d$/.test(key)) dispatch({ type: ACTIONS.DIGIT, digit: key });
            else if (key === "." || key === ",") dispatch({ type: ACTIONS.DOT });
            else if (keyMap[key]) dispatch({ type: ACTIONS.OPERATOR, operator: keyMap[key] });
            else if (key === "Enter" || key === "=") { event.preventDefault(); dispatch({ type: ACTIONS.EQUALS }); }
            else if (key === "Backspace") dispatch({ type: ACTIONS.BACKSPACE });
            else if (key === "Escape") dispatch({ type: ACTIONS.CLEAR });
            else if (key === "Delete") dispatch({ type: ACTIONS.CLEAR_ENTRY });
            else if (key === "%") dispatch({ type: ACTIONS.PERCENT });
            else return;
        }

        window.addEventListener("keydown", onKeyDown);
        return () => window.removeEventListener("keydown", onKeyDown);
    }, []);

    const expression = state.previous !== null ? `${format(state.previous)} ${state.operator ?? ""}` : "";

    return (
        <main className="page">
            <section className="calculator">
                <Display
                    expression={expression}
                    value={state.error ?? format(state.current)}
                    hasMemory={state.memory !== 0}
                    isError={Boolean(state.error)}
                />
                <Keypad dispatch={dispatch} activeOperator={state.overwrite ? state.operator : null} />
            </section>
            <History items={state.history} />
        </main>
    );
}
