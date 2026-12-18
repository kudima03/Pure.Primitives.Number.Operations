using Pure.Primitives.Abstractions.Number;

namespace Pure.Primitives.Number.Operations;

public sealed record Abs<T> : INumber<T>
    where T : System.Numerics.INumber<T>
{
    private readonly INumber<T> _number;

    public Abs(INumber<T> number)
    {
        _number = number;
    }

    public T NumberValue => T.Abs(_number.NumberValue);

    public bool Equals(Abs<T>? other)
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
