using System.Collections;

namespace Generics;

// Завдання 2: generic-стек на основі масиву, що розширюється
public class MyStack<T> : IEnumerable<T>
{
    private T[] _items = new T[4];

    public int Count { get; private set; }

    public void Push(T item)
    {
        if (Count == _items.Length) Array.Resize(ref _items, _items.Length * 2);
        _items[Count++] = item;
    }

    public T Pop()
    {
        if (Count == 0) throw new InvalidOperationException("Стек порожній");
        T item = _items[--Count];
        _items[Count] = default!; // не тримаємо посилання на видалений елемент
        return item;
    }

    public T Peek()
    {
        if (Count == 0) throw new InvalidOperationException("Стек порожній");
        return _items[Count - 1];
    }

    // обхід від вершини до дна
    public IEnumerator<T> GetEnumerator()
    {
        for (int i = Count - 1; i >= 0; i--) yield return _items[i];
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
