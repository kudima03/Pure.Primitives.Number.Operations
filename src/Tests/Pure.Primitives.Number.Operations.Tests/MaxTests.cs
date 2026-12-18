using Pure.Primitives.Abstractions.Number;

namespace Pure.Primitives.Number.Operations.Tests;

public sealed record MaxTests
{
    [Fact]
    public void TakeMax()
    {
        const int a = 10;
        const int b = 20;
        const int c = 30;

        INumber<int> max = new Max<int>(new Int(a), new Int(b), new Int(c));

        Assert.Equal(30, max.NumberValue);
    }

    [Fact]
    public void TakeMaxFromSameValues()
    {
        IEnumerable<INumber<int>> numbers = Enumerable.Repeat(new Int(10), 10);

        INumber<int> max = new Max<int>(numbers);

        Assert.Equal(10, max.NumberValue);
    }

    [Fact]
    public void ThrowsExceptionOnEmptyCollection()
    {
        INumber<int> max = new Max<int>([]);
        _ = Assert.Throws<ArgumentException>(() => max.NumberValue);
    }

    [Fact]
    public void ThrowsExceptionOnEquals()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new Max<float>(new Float(10)).Equals(new Max<float>(new Float(10)))
        );
    }

    [Fact]
    public void ThrowsExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new Max<float>(new Float(10)).Equals(new object())
        );
    }

    [Fact]
    public void ThrowsExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new Max<float>(new Float(10)).GetHashCode()
        );
    }

    [Fact]
    public void ThrowsExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new Max<float>(new Float(10)).ToString()
        );
    }
}
