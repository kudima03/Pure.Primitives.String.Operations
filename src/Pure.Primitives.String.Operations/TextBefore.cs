using System.Collections;
using Pure.Primitives.Abstractions.Char;
using Pure.Primitives.Abstractions.String;

namespace Pure.Primitives.String.Operations;

public sealed record TextBefore : IString
{
    private readonly IString _text;

    private readonly IString _separator;

    public TextBefore(IString text, IString separator)
    {
        _text = text;
        _separator = separator;
    }

    public string TextValue =>
        _text.TextValue.IndexOf(_separator.TextValue, StringComparison.Ordinal)
            is var index
                and >= 0
            ? _text.TextValue[..index]
            : throw new ArgumentException();

    public IEnumerator<IChar> GetEnumerator()
    {
        return TextValue.Select(symbol => new Char.Char(symbol)).GetEnumerator();
    }

    public bool Equals(TextBefore? other)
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

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}
