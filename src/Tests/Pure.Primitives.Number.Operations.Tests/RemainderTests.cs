using Pure.Primitives.Abstractions.Number;

namespace Pure.Primitives.Number.Operations.Tests;

public sealed record RemainderTests
{
    [Fact]
    public void TakesRemainderCorrectly()
    {
        const float a = 10.1F;
        const float b = 20.2F;
        const float c = 30.3F;

        INumber<float> remainder = new Remainder<float>(
            new Float(a),
            new Float(b),
            new Float(c)
        );

        Assert.Equal(a % b % c, remainder.NumberValue);
    }

    [Fact]
    public void ThrowsExceptionOnEmptyCollection()
    {
        INumber<int> remainder = new Remainder<int>([]);
        _ = Assert.Throws<ArgumentException>(() => remainder.NumberValue);
    }

    [Fact]
    public void ThrowsExceptionOnEquals()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new Remainder<float>(new Float(10)).Equals(
                new Remainder<float>(new Float(10))
            )
        );
    }

    [Fact]
    public void ThrowsExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new Remainder<float>(new Float(10)).Equals(new object())
        );
    }

    [Fact]
    public void ThrowsExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new Remainder<float>(new Float(10)).GetHashCode()
        );
    }

    [Fact]
    public void ThrowsExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new Remainder<float>(new Float(10)).ToString()
        );
    }
}
