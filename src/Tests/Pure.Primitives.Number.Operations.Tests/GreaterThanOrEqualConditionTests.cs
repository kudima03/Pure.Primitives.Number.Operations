using Pure.Primitives.Abstractions.Bool;
using Pure.Primitives.Abstractions.Number;

namespace Pure.Primitives.Number.Operations.Tests;

public sealed record GreaterThanOrEqualConditionTests
{
    [Fact]
    public void TakesPositiveResultOnSameValues()
    {
        IBool condition = new GreaterThanOrEqualCondition<int>(
            new Int(10),
            new Int(10),
            new Int(10)
        );
        Assert.True(condition.BoolValue);
    }

    [Fact]
    public void TakesNegativeResultOnAscendingValues()
    {
        IBool condition = new GreaterThanOrEqualCondition<int>(
            new Int(10),
            new Int(11),
            new Int(12)
        );
        Assert.False(condition.BoolValue);
    }

    [Fact]
    public void TakesPositiveResultOnDescendingValues()
    {
        IBool condition = new GreaterThanOrEqualCondition<int>(
            new Int(12),
            new Int(11),
            new Int(10)
        );
        Assert.True(condition.BoolValue);
    }

    [Fact]
    public void TakesNegativeResultOnAllAscendingOneSameValue()
    {
        IBool condition = new GreaterThanOrEqualCondition<int>(
            new Int(11),
            new Int(12),
            new Int(13),
            new Int(13)
        );
        Assert.False(condition.BoolValue);
    }

    [Fact]
    public void TakesPositiveResultOnAllDescendingOneSameValue()
    {
        IBool condition = new GreaterThanOrEqualCondition<int>(
            new Int(12),
            new Int(11),
            new Int(10),
            new Int(10)
        );
        Assert.True(condition.BoolValue);
    }

    [Fact]
    public void TakesPositiveResultOnSingleElementInCollection()
    {
        IBool condition = new GreaterThanOrEqualCondition<int>(new Int(10));
        Assert.True(condition.BoolValue);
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
    [InlineData(new double[] { double.PositiveInfinity, double.PositiveInfinity }, true)]
    [InlineData(new double[] { double.NegativeInfinity, double.NegativeInfinity }, true)]
    [InlineData(new double[] { double.PositiveInfinity }, true)]
    [InlineData(new double[] { -0.0, 0.0 }, true)]
    [InlineData(new double[] { 0.0, -0.0, 0.0 }, true)]
    public void FollowsFloatingPointComparison(double[] values, bool expected)
    {
        IBool doubles = new GreaterThanOrEqualCondition<double>(
            values.Select(x => new RawNumber<double>(x))
        );
        IBool floats = new GreaterThanOrEqualCondition<float>(
            values.Select(x => new RawNumber<float>((float)x))
        );
        IBool halves = new GreaterThanOrEqualCondition<Half>(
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

        IBool condition = new GreaterThanOrEqualCondition<int>(Numbers());

        Assert.True(condition.BoolValue);
        Assert.Equal(1, enumerations);
    }

    [Fact]
    public void ThrowsExceptionOnEmptyCollection()
    {
        IBool condition = new GreaterThanOrEqualCondition<int>([]);
        _ = Assert.Throws<ArgumentException>(() => condition.BoolValue);
    }

    [Fact]
    public void ThrowsExceptionOnEquals()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new GreaterThanOrEqualCondition<float>(new Float(10)).Equals(
                new GreaterThanOrEqualCondition<float>(new Float(10))
            )
        );
    }

    [Fact]
    public void ThrowsExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new GreaterThanOrEqualCondition<float>(new Float(10)).Equals(new object())
        );
    }

    [Fact]
    public void ThrowsExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new GreaterThanOrEqualCondition<float>(new Float(10)).GetHashCode()
        );
    }

    [Fact]
    public void ThrowsExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new GreaterThanOrEqualCondition<float>(new Float(10)).ToString()
        );
    }
}
