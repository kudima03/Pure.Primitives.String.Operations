using Pure.Primitives.Abstractions.Bool;
using Pure.Primitives.Abstractions.String;

namespace Pure.Primitives.String.Operations;

public sealed record EmptyTextCondition : IBool
{
    private readonly IEnumerable<IString> _values;

    public EmptyTextCondition(params IEnumerable<IString> values)
    {
        _values = values;
    }

    public bool BoolValue =>
        !_values.Any()
            ? throw new ArgumentException()
            : _values.All(x => x.TextValue.Length == 0);

    public bool Equals(EmptyTextCondition? other)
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
