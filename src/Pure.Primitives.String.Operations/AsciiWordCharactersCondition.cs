using Pure.Primitives.Abstractions.Bool;
using Pure.Primitives.Abstractions.String;

namespace Pure.Primitives.String.Operations;

public sealed record AsciiWordCharactersCondition : IBool
{
    private readonly IEnumerable<IString> _values;

    public AsciiWordCharactersCondition(params IEnumerable<IString> values)
    {
        _values = values;
    }

    public bool BoolValue =>
        !_values.Any()
            ? throw new ArgumentException()
            : _values.All(x =>
                x.TextValue.All(symbol =>
                    char.IsAsciiLetterOrDigit(symbol) || symbol == '_'
                )
            );

    public bool Equals(AsciiWordCharactersCondition? other)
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
