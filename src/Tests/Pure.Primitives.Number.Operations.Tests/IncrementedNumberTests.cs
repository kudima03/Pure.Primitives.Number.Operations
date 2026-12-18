using Pure.Primitives.Abstractions.Number;

namespace Pure.Primitives.Number.Operations.Tests;

public sealed record IncrementedNumberTests
{
    [Fact]
    public void IncrementFloat()
    {
        const float sample = 10.3F;

        INumber<float> number = new IncrementedNumber<float>(new Float(sample));

        Assert.Equal(sample + 1, number.NumberValue);
    }

    [Fact]
    public void IncrementInt()
    {
        const int sample = 0;

        INumber<int> number = new IncrementedNumber<int>(new Int(sample));

        Assert.Equal(sample + 1, number.NumberValue);
    }

    [Fact]
    public void IncrementDouble()
    {
        const double sample = -10.763467567;

        INumber<double> number = new IncrementedNumber<double>(new Double(sample));

        Assert.Equal(sample + 1, number.NumberValue);
    }

    [Fact]
    public void ThrowsExceptionOnOverflow()
    {
        INumber<int> valueWithOverflow = new IncrementedNumber<int>(new MaxInt());
        _ = Assert.Throws<OverflowException>(() => valueWithOverflow.NumberValue);
    }

    [Fact]
    public void ThrowsExceptionOnEquals()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new IncrementedNumber<float>(new Float(10)).Equals(
                new IncrementedNumber<float>(new Float(10))
            )
        );
    }

    [Fact]
    public void ThrowsExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new IncrementedNumber<float>(new Float(10)).Equals(new object())
        );
    }

    [Fact]
    public void ThrowsExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new IncrementedNumber<float>(new Float(10)).GetHashCode()
        );
    }

    [Fact]
    public void ThrowsExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new IncrementedNumber<float>(new Float(10)).ToString()
        );
    }
}
