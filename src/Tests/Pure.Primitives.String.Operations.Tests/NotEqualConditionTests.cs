using Pure.Primitives.Abstractions.Bool;

namespace Pure.Primitives.String.Operations.Tests;

public sealed record NotEqualConditionTests
{
    [Fact]
    public void TakesNegativeResultOnSameValues()
    {
        IBool equality = new NotEqualCondition(
            new String("Hello, world!"),
            new String("Hello, world!"),
            new String("Hello, world!"),
            new String("Hello, world!"),
            new String("Hello, world!")
        );

        Assert.False(equality.BoolValue);
    }

    [Fact]
    public void TakesNegativeResultOnTwoSameValues()
    {
        IBool equality = new NotEqualCondition(
            new String("Hello, world!"),
            new String("Hello, world!")
        );

        Assert.False(equality.BoolValue);
    }

    [Fact]
    public void TakesPositiveResultOnDifferentValues()
    {
        IBool equality = new NotEqualCondition(
            new String("Hello, world!1"),
            new String("Hello, world!2"),
            new String("Hello, world!3"),
            new String("Hello, world!4"),
            new String("Hello, world!5")
        );

        Assert.True(equality.BoolValue);
    }

    [Fact]
    public void TakesPositiveResultOnAllSameOneDifferentValue()
    {
        IBool equality = new NotEqualCondition(
            new String("Hello, world!"),
            new String("Hello, world!"),
            new String("Hello, world!"),
            new String("Hello, world!"),
            new String("Hello, world!1")
        );

        Assert.True(equality.BoolValue);
    }

    [Fact]
    public void ThrowsExceptionOnSingleElementInCollection()
    {
        IBool equality = new NotEqualCondition(new EmptyString());
        Assert.False(equality.BoolValue);
    }

    [Fact]
    public void ThrowsExceptionOnEmptyCollection()
    {
        IBool equality = new NotEqualCondition();
        _ = Assert.Throws<ArgumentException>(() => equality.BoolValue);
    }

    [Fact]
    public void ThrowsExceptionOnEquals()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new NotEqualCondition(new EmptyString()).Equals(
                new NotEqualCondition(new EmptyString())
            )
        );
    }

    [Fact]
    public void ThrowsExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new NotEqualCondition(new EmptyString()).Equals(new object())
        );
    }

    [Fact]
    public void ThrowsExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new NotEqualCondition(new EmptyString()).GetHashCode()
        );
    }

    [Fact]
    public void ThrowsExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new NotEqualCondition(new EmptyString()).ToString()
        );
    }
}
