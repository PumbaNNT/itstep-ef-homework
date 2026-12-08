namespace Generics;

public static class Utils
{
    // Завдання 1: generic-обмін значеннями двох змінних
    public static void Swap<T>(ref T first, ref T second)
    {
        (first, second) = (second, first);
    }
}
