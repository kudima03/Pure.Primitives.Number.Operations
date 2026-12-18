using Pure.Primitives.Abstractions.Number;
using Pure.Primitives.Random.Number;

namespace Pure.Primitives.Number.Operations.Tests;

public sealed record DecrementedNumberTests
{
    [Fact]
    public void DecrementFloat()
    {
        INumber<float> sample = new RandomFloat();

        INumber<float> number = new DecrementedNumber<float>(sample);

        Assert.Equal(sample.NumberValue - 1, number.NumberValue);
    }

    [Fact]
    public void DecrementInt()
    {
        INumber<int> sample = new RandomInt();

        INumber<int> number = new DecrementedNumber<int>(sample);

        Assert.Equal(sample.NumberValue - 1, number.NumberValue);
    }

    [Fact]
    public void DecrementDouble()
    {
        INumber<double> sample = new RandomDouble();

        INumber<double> number = new DecrementedNumber<double>(sample);

        Assert.Equal(sample.NumberValue - 1, number.NumberValue);
    }

    [Fact]
    public void ThrowsExceptionOnUnderflow()
    {
        INumber<int> valueWithUnderflow = new DecrementedNumber<int>(new MinInt());
        _ = Assert.Throws<OverflowException>(() => valueWithUnderflow.NumberValue);
    }

    [Fact]
    public void ThrowsExceptionOnEquals()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new DecrementedNumber<float>(new Float(10)).Equals(
                new DecrementedNumber<float>(new Float(10))
            )
        );
    }

    [Fact]
    public void ThrowsExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new DecrementedNumber<float>(new Float(10)).Equals(new object())
        );
    }

    [Fact]
    public void ThrowsExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new DecrementedNumber<float>(new Float(10)).GetHashCode()
        );
    }

    [Fact]
    public void ThrowsExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new DecrementedNumber<float>(new Float(10)).ToString()
        );
    }
}
