using Pure.Primitives.Abstractions.Number;

namespace Pure.Primitives.Number.Operations;

public sealed record Max<T> : INumber<T>
    where T : System.Numerics.INumber<T>
{
    private readonly IEnumerable<INumber<T>> _numbers;

    public Max(params IEnumerable<INumber<T>> numbers)
    {
        _numbers = numbers;
    }

    public T NumberValue =>
        !_numbers.Any()
            ? throw new ArgumentException()
            : _numbers.Max(x => x.NumberValue)!;

    public bool Equals(Max<T>? other)
    {
        throw new NotSupportedException();
    }

    public override int GetHashCode()
    {
        throw new NotSupportedException();
    }

    public override string ToString()
    {
        throw new NotSupportedException();
    }
}
