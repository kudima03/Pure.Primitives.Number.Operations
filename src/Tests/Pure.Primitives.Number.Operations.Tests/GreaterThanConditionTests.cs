using Pure.Primitives.Abstractions.Bool;
using Pure.Primitives.Abstractions.Number;

namespace Pure.Primitives.Number.Operations.Tests;

public sealed record GreaterThanConditionTests
{
    [Fact]
    public void TakesNegativeResultOnSameValues()
    {
        IBool isGreaterThan = new GreaterThanCondition<int>(
            new Int(10),
            new Int(10),
            new Int(10)
        );
        Assert.False(isGreaterThan.BoolValue);
    }

    [Fact]
    public void TakesNegativeResultOnAscendingValues()
    {
        IBool isGreaterThan = new GreaterThanCondition<int>(
            new Int(10),
            new Int(11),
            new Int(12)
        );
        Assert.False(isGreaterThan.BoolValue);
    }

    [Fact]
    public void TakesPositiveResultOnDescendingValues()
    {
        IBool isGreaterThan = new GreaterThanCondition<int>(
            new Int(12),
            new Int(11),
            new Int(10)
        );
        Assert.True(isGreaterThan.BoolValue);
    }

    [Fact]
    public void TakesNegativeResultOnAllAscendingOneSameValue()
    {
        IBool isGreaterThan = new GreaterThanCondition<int>(
            new Int(11),
            new Int(12),
            new Int(13),
            new Int(13)
        );
        Assert.False(isGreaterThan.BoolValue);
    }

    [Fact]
    public void TakesPositiveResultOnSingleElementInCollection()
    {
        IBool isGreaterThan = new GreaterThanCondition<int>(new Int(10));
        Assert.True(isGreaterThan.BoolValue);
    }

    [Theory]
    [InlineData(new double[] { double.NaN, 1 }, false)]
    [InlineData(new double[] { 1, double.NaN }, false)]
    [InlineData(new double[] { 1, double.NaN, 2 }, false)]
    [InlineData(new double[] { 2, double.NaN, 1 }, false)]
    [InlineData(new double[] { double.NaN, double.NaN }, false)]
    [InlineData(new double[] { double.NaN }, true)]
    [InlineData(new double[] { double.NegativeInfinity, double.PositiveInfinity }, false)]
    [InlineData(new double[] { double.PositiveInfinity, double.NegativeInfinity }, true)]
    [InlineData(new double[] { 0, double.PositiveInfinity }, false)]
    [InlineData(new double[] { double.PositiveInfinity, 0 }, true)]
    [InlineData(new double[] { double.PositiveInfinity, double.PositiveInfinity }, false)]
    [InlineData(new double[] { double.NegativeInfinity, double.NegativeInfinity }, false)]
    [InlineData(new double[] { double.PositiveInfinity }, true)]
    [InlineData(new double[] { -0.0, 0.0 }, false)]
    [InlineData(new double[] { 0.0, -0.0, 0.0 }, false)]
    public void FollowsFloatingPointComparison(double[] values, bool expected)
    {
        IBool doubles = new GreaterThanCondition<double>(
            values.Select(x => new RawNumber<double>(x))
        );
        IBool floats = new GreaterThanCondition<float>(
            values.Select(x => new RawNumber<float>((float)x))
        );
        IBool halves = new GreaterThanCondition<Half>(
            values.Select(x => new RawNumber<Half>((Half)x))
        );

        Assert.Equal(expected, doubles.BoolValue);
        Assert.Equal(expected, floats.BoolValue);
        Assert.Equal(expected, halves.BoolValue);
    }

    [Fact]
    public void EnumeratesValuesOnce()
    {
        int enumerations = 0;

        IEnumerable<INumber<int>> Numbers()
        {
            enumerations++;
            yield return new Int(2);
            yield return new Int(1);
        }

        IBool condition = new GreaterThanCondition<int>(Numbers());

        Assert.True(condition.BoolValue);
        Assert.Equal(1, enumerations);
    }

    [Fact]
    public void ThrowsExceptionOnEmptyCollection()
    {
        IBool isGreaterThan = new GreaterThanCondition<int>([]);
        _ = Assert.Throws<ArgumentException>(() => isGreaterThan.BoolValue);
    }

    [Fact]
    public void ThrowsExceptionOnEquals()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new GreaterThanCondition<float>(new Float(10)).Equals(
                new GreaterThanCondition<float>(new Float(10))
            )
        );
    }

    [Fact]
    public void ThrowsExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new GreaterThanCondition<float>(new Float(10)).Equals(new object())
        );
    }

    [Fact]
    public void ThrowsExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new GreaterThanCondition<float>(new Float(10)).GetHashCode()
        );
    }

    [Fact]
    public void ThrowsExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new GreaterThanCondition<float>(new Float(10)).ToString()
        );
    }
}
