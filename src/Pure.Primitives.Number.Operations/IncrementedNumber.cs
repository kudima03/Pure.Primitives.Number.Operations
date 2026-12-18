using Pure.Primitives.Abstractions.Number;

namespace Pure.Primitives.Number.Operations;

public sealed record IncrementedNumber<T> : INumber<T>
    where T : System.Numerics.INumber<T>
{
    private readonly INumber<T> _number;

    public IncrementedNumber(INumber<T> number)
    {
        _number = number;
    }

    public T NumberValue => _number.NumberValue + T.One;

    public bool Equals(IncrementedNumber<T>? other)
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
