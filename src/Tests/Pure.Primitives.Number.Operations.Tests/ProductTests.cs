using Pure.Primitives.Abstractions.Number;

namespace Pure.Primitives.Number.Operations.Tests;

public sealed record ProductTests
{
    [Fact]
    public void TakeProduct()
    {
        const int a = 10;
        const int b = 20;
        const int c = 30;

        INumber<int> product = new Product<int>(new Int(a), new Int(b), new Int(c));

        Assert.Equal(a * b * c, product.NumberValue);
    }

    [Fact]
    public void TakeProductFromLargeCollection()
    {
        IEnumerable<double> numbers =
        [
            .. Enumerable.Range(0, 10000).Select(_ => System.Random.Shared.NextDouble()),
        ];
        INumber<double> product = new Product<double>(numbers.Select(x => new Double(x)));
        Assert.Equal(numbers.Aggregate((x, y) => x * y), product.NumberValue);
    }

    [Fact]
    public void TakeProductFromEmptyCollectionAsOne()
    {
        INumber<int> product = new Product<int>([]);
        Assert.Equal(1, product.NumberValue);
    }

    [Fact]
    public void ThrowsExceptionOnOverflow()
    {
        INumber<int> valueWithOverflow = new Product<int>(new MaxInt(), new Int(2));
        _ = Assert.Throws<OverflowException>(() => valueWithOverflow.NumberValue);
    }

    [Fact]
    public void ThrowsExceptionOnEquals()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new Product<float>(new Float(10)).Equals(new Product<float>(new Float(10)))
        );
    }

    [Fact]
    public void ThrowsExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new Product<float>(new Float(10)).Equals(new object())
        );
    }

    [Fact]
    public void ThrowsExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new Product<float>(new Float(10)).GetHashCode()
        );
    }

    [Fact]
    public void ThrowsExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new Product<float>(new Float(10)).ToString()
        );
    }
}
