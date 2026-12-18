using Pure.Primitives.Abstractions.Bool;
using Pure.Primitives.Abstractions.String;

namespace Pure.Primitives.String.Operations;

public sealed record NotEqualCondition : IBool
{
    private readonly IEnumerable<IString> _values;

    public NotEqualCondition(params IEnumerable<IString> values)
    {
        _values = values;
    }

    public bool BoolValue =>
        !_values.Any()
            ? throw new ArgumentException()
            : _values.DistinctBy(x => x.TextValue).Count() > 1;

    public bool Equals(NotEqualCondition? other)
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
