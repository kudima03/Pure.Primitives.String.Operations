using System.Collections;
using Pure.Primitives.Abstractions.Char;
using Pure.Primitives.Abstractions.String;

namespace Pure.Primitives.String.Operations;

public sealed record CommaJoinedString : IString
{
    private readonly IString _joinedString;

    private CommaJoinedString(IString joinedString)
    {
        _joinedString = joinedString;
    }

    public CommaJoinedString(params IEnumerable<IString> values)
        : this(new JoinedString(new CommaString(), values)) { }

    public string TextValue => _joinedString.TextValue;

    public IEnumerator<IChar> GetEnumerator()
    {
        return _joinedString.GetEnumerator();
    }

    public bool Equals(CommaJoinedString? other)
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
