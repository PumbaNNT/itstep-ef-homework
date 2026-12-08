import { format } from "../calculatorReducer.js";

export default function History({ items }) {
    return (
        <aside className="history">
            <h2>Історія</h2>
            {items.length === 0 ? (
                <p className="history__empty">Обчислень ще немає</p>
            ) : (
                <ul>
                    {items.map((item, index) => (
                        <li key={index}>
                            <span className="history__expression">{item.expression} =</span>
                            <span className="history__result">{format(item.result)}</span>
                        </li>
                    ))}
                </ul>
            )}
        </aside>
    );
}
