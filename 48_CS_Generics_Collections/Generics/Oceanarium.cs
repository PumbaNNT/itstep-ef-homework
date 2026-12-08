using System.Collections;

namespace Generics;

// Завдання 3: Океанаріум та його мешканці. Підтримка foreach через IEnumerable / yield.
public abstract class SeaCreature(string name, double lengthMeters)
{
    public string Name { get; } = name;
    public double LengthMeters { get; } = lengthMeters;
    public abstract string Kind { get; }

    public override string ToString() => $"{Kind,-10} {Name,-10} довжина {LengthMeters} м. {Details()}";
    protected abstract string Details();
}

public class Shark(string name, double length, string species) : SeaCreature(name, length)
{
    public string Species { get; } = species;
    public override string Kind => "Акула";
    protected override string Details() => $"Вид: {Species}";
}

public class Dolphin(string name, double length, int age) : SeaCreature(name, length)
{
    public int Age { get; } = age;
    public override string Kind => "Дельфін";
    protected override string Details() => $"Вік: {Age} р.";
}

public class Octopus(string name, double length, int tentacles) : SeaCreature(name, length)
{
    public int Tentacles { get; } = tentacles;
    public override string Kind => "Восьминіг";
    protected override string Details() => $"Щупалець: {Tentacles}";
}

public class Turtle(string name, double length, int age) : SeaCreature(name, length)
{
    public int Age { get; } = age;
    public override string Kind => "Черепаха";
    protected override string Details() => $"Вік: {Age} р.";
}

public class Oceanarium(string title) : IEnumerable<SeaCreature>
{
    private readonly List<SeaCreature> _creatures = new();

    public string Title { get; } = title;

    public void Add(SeaCreature creature) => _creatures.Add(creature);

    public IEnumerator<SeaCreature> GetEnumerator()
    {
        foreach (var creature in _creatures) yield return creature;
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    // іменований ітератор
    public IEnumerable<SeaCreature> LongerThan(double meters)
    {
        foreach (var creature in _creatures)
            if (creature.LengthMeters > meters) yield return creature;
    }
}
