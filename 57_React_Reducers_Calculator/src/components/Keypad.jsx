import { ACTIONS } from "../calculatorReducer.js";

// Кожна кнопка описана даними: підпис, вигляд і дія для dispatch
const buttons = [
    { label: "MC", kind: "memory", action: { type: ACTIONS.MEMORY, op: "MC" } },
    { label: "MR", kind: "memory", action: { type: ACTIONS.MEMORY, op: "MR" } },
    { label: "M+", kind: "memory", action: { type: ACTIONS.MEMORY, op: "M+" } },
    { label: "M−", kind: "memory", action: { type: ACTIONS.MEMORY, op: "M-" } },

    { label: "%", kind: "function", action: { type: ACTIONS.PERCENT } },
    { label: "CE", kind: "function", action: { type: ACTIONS.CLEAR_ENTRY } },
    { label: "C", kind: "function", action: { type: ACTIONS.CLEAR } },
    { label: "⌫", kind: "function", action: { type: ACTIONS.BACKSPACE } },

    { label: "¹⁄ₓ", kind: "function", action: { type: ACTIONS.UNARY, fn: "reciprocal" } },
    { label: "x²", kind: "function", action: { type: ACTIONS.UNARY, fn: "square" } },
    { label: "√x", kind: "function", action: { type: ACTIONS.UNARY, fn: "sqrt" } },
    { label: "÷", kind: "operator", action: { type: ACTIONS.OPERATOR, operator: "÷" } },

    ...["7", "8", "9"].map(d => ({ label: d, kind: "digit", action: { type: ACTIONS.DIGIT, digit: d } })),
    { label: "×", kind: "operator", action: { type: ACTIONS.OPERATOR, operator: "×" } },

    ...["4", "5", "6"].map(d => ({ label: d, kind: "digit", action: { type: ACTIONS.DIGIT, digit: d } })),
    { label: "−", kind: "operator", action: { type: ACTIONS.OPERATOR, operator: "−" } },

    ...["1", "2", "3"].map(d => ({ label: d, kind: "digit", action: { type: ACTIONS.DIGIT, digit: d } })),
    { label: "+", kind: "operator", action: { type: ACTIONS.OPERATOR, operator: "+" } },

    { label: "±", kind: "digit", action: { type: ACTIONS.TOGGLE_SIGN } },
    { label: "0", kind: "digit", action: { type: ACTIONS.DIGIT, digit: "0" } },
    { label: ".", kind: "digit", action: { type: ACTIONS.DOT } },
    { label: "=", kind: "equals", action: { type: ACTIONS.EQUALS } }
];

export default function Keypad({ dispatch, activeOperator }) {
    return (
        <div className="keypad">
            {buttons.map(button => (
                <button
                    key={button.label}
                    className={`key key--${button.kind} ${button.kind === "operator" && activeOperator === button.action.operator ? "key--active" : ""}`}
                    onClick={() => dispatch(button.action)}
                >
                    {button.label}
                </button>
            ))}
        </div>
    );
}
