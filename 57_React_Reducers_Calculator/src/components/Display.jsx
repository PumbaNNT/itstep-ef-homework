export default function Display({ expression, value, hasMemory, isError }) {
    // довгі числа зменшуємо, щоб влізли в екран
    const size = value.length > 14 ? "display__value--small" : value.length > 10 ? "display__value--medium" : "";

    return (
        <div className="display">
            <div className="display__top">
                <span className="display__memory">{hasMemory ? "M" : ""}</span>
                <span className="display__expression">{expression}</span>
            </div>
            <div className={`display__value ${size} ${isError ? "display__value--error" : ""}`} data-testid="display">
                {value}
            </div>
        </div>
    );
}
