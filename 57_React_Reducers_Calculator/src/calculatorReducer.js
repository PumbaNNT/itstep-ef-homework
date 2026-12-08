// Увесь стан калькулятора змінюється лише через reducer: (state, action) => newState

export const ACTIONS = {
    DIGIT: "digit",
    DOT: "dot",
    OPERATOR: "operator",
    EQUALS: "equals",
    CLEAR: "clear",          // C  — повне скидання
    CLEAR_ENTRY: "clearEntry", // CE — очистити поточне число
    BACKSPACE: "backspace",
    TOGGLE_SIGN: "toggleSign",
    PERCENT: "percent",
    UNARY: "unary",          // √x, x², 1/x
    MEMORY: "memory"         // MC, MR, M+, M-
};

export const initialState = {
    current: "0",       // число на екрані
    previous: null,     // перший операнд
    operator: null,     // + − × ÷
    overwrite: false,   // наступна цифра замінює число (після = чи операції)
    error: null,
    memory: 0,
    history: []         // останні обчислення
};

const MAX_DIGITS = 16;

export function calculatorReducer(state, action) {
    if (state.error && action.type !== ACTIONS.CLEAR && action.type !== ACTIONS.MEMORY) {
        // після помилки (ділення на 0) будь-яка дія починає з чистого аркуша
        state = { ...initialState, memory: state.memory, history: state.history };
        if (action.type !== ACTIONS.DIGIT && action.type !== ACTIONS.DOT) return state;
    }

    switch (action.type) {
        case ACTIONS.DIGIT: {
            if (state.overwrite) return { ...state, current: action.digit, overwrite: false };
            if (state.current === "0") return { ...state, current: action.digit };
            if (state.current.replace(/[-.]/g, "").length >= MAX_DIGITS) return state;
            return { ...state, current: state.current + action.digit };
        }

        case ACTIONS.DOT: {
            if (state.overwrite) return { ...state, current: "0.", overwrite: false };
            if (state.current.includes(".")) return state;
            return { ...state, current: state.current + "." };
        }

        case ACTIONS.OPERATOR: {
            // повторне натискання оператора лише змінює його
            if (state.overwrite && state.previous !== null && state.operator) {
                return { ...state, operator: action.operator };
            }
            if (state.previous === null || !state.operator) {
                return { ...state, previous: state.current, operator: action.operator, overwrite: true };
            }
            // ланцюжок: 2 + 3 × → спочатку рахуємо 2 + 3
            const result = compute(state.previous, state.current, state.operator);
            if (result.error) return { ...state, ...result, previous: null, operator: null };
            return { ...state, previous: result.value, current: result.value, operator: action.operator, overwrite: true };
        }

        case ACTIONS.EQUALS: {
            if (state.previous === null || !state.operator) return state;
            const expression = `${format(state.previous)} ${state.operator} ${format(state.current)}`;
            const result = compute(state.previous, state.current, state.operator);
            if (result.error) return { ...state, ...result, previous: null, operator: null };
            return {
                ...state,
                current: result.value,
                previous: null,
                operator: null,
                overwrite: true,
                history: [{ expression, result: result.value }, ...state.history].slice(0, 10)
            };
        }

        case ACTIONS.CLEAR:
            return { ...initialState, memory: state.memory, history: state.history };

        case ACTIONS.CLEAR_ENTRY:
            return { ...state, current: "0", overwrite: false };

        case ACTIONS.BACKSPACE: {
            if (state.overwrite) return state;
            const next = state.current.slice(0, -1);
            return { ...state, current: next === "" || next === "-" ? "0" : next };
        }

        case ACTIONS.TOGGLE_SIGN:
            if (state.current === "0") return state;
            return {
                ...state,
                current: state.current.startsWith("-") ? state.current.slice(1) : "-" + state.current
            };

        case ACTIONS.PERCENT: {
            // 200 + 10% = 200 + 20 ; без операції: 10% = 0.1
            const value = Number(state.current);
            const base = state.previous !== null && (state.operator === "+" || state.operator === "−")
                ? Number(state.previous) * value / 100
                : value / 100;
            return { ...state, current: toText(base), overwrite: true };
        }

        case ACTIONS.UNARY: {
            const value = Number(state.current);
            let result;
            if (action.fn === "sqrt") {
                if (value < 0) return { ...state, error: "Некоректне значення" };
                result = Math.sqrt(value);
            } else if (action.fn === "square") {
                result = value * value;
            } else if (action.fn === "reciprocal") {
                if (value === 0) return { ...state, error: "Ділення на нуль" };
                result = 1 / value;
            } else {
                return state;
            }
            return { ...state, current: toText(result), overwrite: true };
        }

        case ACTIONS.MEMORY: {
            const value = Number(state.current);
            switch (action.op) {
                case "MC": return { ...state, memory: 0 };
                case "MR": return { ...state, current: toText(state.memory), overwrite: true, error: null };
                case "M+": return { ...state, memory: state.memory + value, overwrite: true };
                case "M-": return { ...state, memory: state.memory - value, overwrite: true };
                default: return state;
            }
        }

        default:
            return state;
    }
}

function compute(a, b, operator) {
    const x = Number(a);
    const y = Number(b);
    switch (operator) {
        case "+": return { value: toText(x + y) };
        case "−": return { value: toText(x - y) };
        case "×": return { value: toText(x * y) };
        case "÷":
            if (y === 0) return { error: "Ділення на нуль" };
            return { value: toText(x / y) };
        default: return { value: b };
    }
}

// прибираємо похибки на зразок 0.1 + 0.2 = 0.30000000000000004
function toText(number) {
    if (!Number.isFinite(number)) return "0";
    return String(Number(number.toPrecision(12)));
}

// форматування для екрана: 1234567.5 → 1 234 567.5
export function format(text) {
    if (text === null || text === undefined) return "";
    if (text.includes("e")) return text;
    const [integer, fraction] = text.split(".");
    const grouped = Number(integer).toLocaleString("uk-UA").replace(/ /g, " ");
    const sign = integer.startsWith("-") && grouped === "0" ? "-" : "";
    return sign + grouped + (fraction !== undefined ? "." + fraction : "");
}
