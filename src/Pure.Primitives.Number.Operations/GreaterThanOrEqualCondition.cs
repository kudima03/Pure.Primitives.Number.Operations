using Pure.Primitives.Abstractions.Bool;
using Pure.Primitives.Abstractions.Number;

namespace Pure.Primitives.Number.Operations;

public sealed record GreaterThanOrEqualCondition<T> : IBool
    where T : System.Numerics.INumber<T>
{
    private readonly IEnumerable<INumber<T>> _values;

    public GreaterThanOrEqualCondition(params IEnumerable<INumber<T>> values)
    {
        _values = values;
    }

    bool IBool.BoolValue
    {
        get
        {
            using IEnumerator<INumber<T>> enumerator = _values.GetEnumerator();

            if (!enumerator.MoveNext())
            {
                throw new ArgumentException();
            }

            T previous = enumerator.Current.NumberValue;

            while (enumerator.MoveNext())
            {
                T current = enumerator.Current.NumberValue;

                if (!(previous >= current))
                {
                    return false;
                }

                previous = current;
            }

            return true;
        }
    }

    public bool Equals(GreaterThanOrEqualCondition<T>? other)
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
