using System.Collections;
using Pure.Primitives.Abstractions.Char;
using Pure.Primitives.Abstractions.String;

namespace Pure.Primitives.String.Operations.Tests;

public sealed record ConcatenatedStringTests
{
    [Fact]
    public void ConcatCorrectly()
    {
        const string a = "Hello";
        const string b = " ";
        const string c = "World";
        const string d = " ";
        const string e = "!";

        IString str = new ConcatenatedString(
            new String(a),
            new String(b),
            new String(c),
            new String(d),
            new String(e)
        );

        Assert.Equal(string.Concat(a, b, c, d, e), str.TextValue);
    }

    [Fact]
    public void EnumeratesAsTyped()
    {
        const string a = "Hello";
        const string b = " ";
        const string c = "World";
        const string d = " ";
        const string e = "!";

        IString str = new ConcatenatedString(
            new String(a),
            new String(b),
            new String(c),
            new String(d),
            new String(e)
        );

        Assert.True(
            string.Concat(a, b, c, d, e).SequenceEqual(str.Select(x => x.CharValue))
        );
    }

    [Fact]
    public void EnumeratesAsUntyped()
    {
        const string a = "Hello";
        const string b = " ";
        const string c = "World";
        const string d = " ";
        const string e = "!";

        IEnumerable str = new ConcatenatedString(
            new String(a),
            new String(b),
            new String(c),
            new String(d),
            new String(e)
        );

        ICollection<IChar> symbols = [];

        foreach (object symbol in str)
        {
            symbols.Add((symbol as IChar)!);
        }

        Assert.True(
            string.Concat(a, b, c, d, e).SequenceEqual(symbols.Select(x => x.CharValue))
        );
    }

    [Fact]
    public void ProduceEmptyStringOnEmptyArguments()
    {
        IString str = new ConcatenatedString([]);
        Assert.Empty(str.TextValue);
    }

    [Fact]
    public void ThrowsExceptionOnEquals()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new ConcatenatedString().Equals(new ConcatenatedString())
        );
    }

    [Fact]
    public void ThrowsExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new ConcatenatedString().Equals(new object())
        );
    }

    [Fact]
    public void ThrowsExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new ConcatenatedString().GetHashCode()
        );
    }

    [Fact]
    public void ThrowsExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new ConcatenatedString().ToString()
        );
    }
}
