using System.Collections;
using Pure.Primitives.Abstractions.Char;
using Pure.Primitives.Abstractions.String;
using Pure.Primitives.Number;

namespace Pure.Primitives.String.Operations.Tests;

public sealed record SubstringTests
{
    [Fact]
    public void TakesSubstringWhenOnlyLengthProvided()
    {
        IString source = new String("Hello, world!");

        const ushort length = 4;

        IString str = new Substring(source, new UShort(length));

        Assert.Equal(source.TextValue[..length], str.TextValue);
    }

    [Fact]
    public void TakesSubstring()
    {
        IString source = new String("Hello, word!");

        const ushort startIndex = 6;
        const ushort length = 4;

        IString str = new Substring(source, new UShort(startIndex), new UShort(length));
        Assert.Equal(source.TextValue.Substring(startIndex, length), str.TextValue);
    }

    [Fact]
    public void EnumeratesAsTyped()
    {
        const string sample = "Hello, word!";

        IString source = new String(sample);

        const ushort startIndex = 6;
        const ushort length = 4;

        IString str = new Substring(source, new UShort(startIndex), new UShort(length));

        Assert.True(
            sample
                .Substring(startIndex, length)
                .SequenceEqual(str.Select(x => x.CharValue))
        );
    }

    [Fact]
    public void EnumeratesAsUntyped()
    {
        const string sample = "Hello, word!";

        IString source = new String(sample);

        const ushort startIndex = 6;
        const ushort length = 4;

        IEnumerable str = new Substring(
            source,
            new UShort(startIndex),
            new UShort(length)
        );

        ICollection<IChar> symbols = [];

        foreach (object symbol in str)
        {
            symbols.Add((symbol as IChar)!);
        }

        Assert.True(
            sample
                .Substring(startIndex, length)
                .SequenceEqual(symbols.Select(x => x.CharValue))
        );
    }

    [Fact]
    public void ThrowsExceptionOnLargeLength()
    {
        IString source = new String("Hello, word!");

        const ushort startIndex = 6;
        const ushort length = 7;

        IString str = new Substring(source, new UShort(startIndex), new UShort(length));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => str.TextValue);
    }

    [Fact]
    public void ThrowsExceptionOnBadStartPosition()
    {
        IString source = new String("Hello, word!");

        const ushort startIndex = 13;
        const ushort length = 4;

        IString str = new Substring(source, new UShort(startIndex), new UShort(length));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => str.TextValue);
    }

    [Fact]
    public void TakesEmptySubstringOnZeroLength()
    {
        IString source = new String("Hello, word!");

        const ushort startIndex = 5;
        const ushort length = 0;

        IString str = new Substring(source, new UShort(startIndex), new UShort(length));
        Assert.Equal(string.Empty, str.TextValue);
    }

    [Fact]
    public void TakesEmptySubstringFromEmptyStringOnZeroLength()
    {
        IString source = new EmptyString();

        const ushort startIndex = 0;
        const ushort length = 0;

        IString str = new Substring(source, new UShort(startIndex), new UShort(length));
        Assert.Equal(string.Empty, str.TextValue);
    }

    [Fact]
    public void ThrowsExceptionOnEquals()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new Substring(new EmptyString(), new UShort(0), new UShort(0)).Equals(
                new Substring(new EmptyString(), new UShort(0), new UShort(0))
            )
        );
    }

    [Fact]
    public void ThrowsExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new Substring(new EmptyString(), new UShort(0), new UShort(0)).Equals(
                new object()
            )
        );
    }

    [Fact]
    public void ThrowsExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new Substring(new EmptyString(), new UShort(0), new UShort(0)).GetHashCode()
        );
    }

    [Fact]
    public void ThrowsExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new Substring(new EmptyString(), new UShort(0), new UShort(0)).ToString()
        );
    }
}
