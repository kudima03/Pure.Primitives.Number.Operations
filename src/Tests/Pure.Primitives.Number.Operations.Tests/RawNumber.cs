using Pure.Primitives.Abstractions.Number;

namespace Pure.Primitives.Number.Operations.Tests;

internal sealed record RawNumber<T> : INumber<T>
    where T : System.Numerics.INumber<T>
{
    public RawNumber(T value)
    {
        NumberValue = value;
    }

    public T NumberValue { get; }
}
