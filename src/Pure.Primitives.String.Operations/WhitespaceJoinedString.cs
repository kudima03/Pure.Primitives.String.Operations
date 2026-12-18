using System.Collections;
using Pure.Primitives.Abstractions.Char;
using Pure.Primitives.Abstractions.String;

namespace Pure.Primitives.String.Operations;

public sealed record WhitespaceJoinedString : IString
{
    private readonly IString _joinedString;

    public WhitespaceJoinedString(params IEnumerable<IString> values)
    {
        _joinedString = new JoinedString(new WhitespaceString(), values);
    }

    public string TextValue => _joinedString.TextValue;

    public IEnumerator<IChar> GetEnumerator()
    {
        return _joinedString.GetEnumerator();
    }

    public bool Equals(WhitespaceJoinedString? other)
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
