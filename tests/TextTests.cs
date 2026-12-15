using DvergrWorkers.Core;

using Xunit;

namespace DvergrWorkers.Tests;

public class TextTests
{
    [Fact]
    public void AStatusIsSavedAsItsTokenAndWords()
    {
        Assert.Equal("$dw_status_idle", Text.Of("$dw_status_idle"));
        Assert.Equal("$dw_status_planting|$piece_sapling_beech", Text.Of("$dw_status_planting", "$piece_sapling_beech"));
        Assert.Equal("$dw_distance_direction|2.5|$dw_north", Text.Of("$dw_distance_direction", 2.5f, "$dw_north"));
    }

    [Theory]
    [InlineData(new string[0], "")]
    [InlineData(new[] { "ore" }, "ore")]
    [InlineData(new[] { "ore", "coal" }, "ore $dw_or coal")]
    [InlineData(new[] { "ore", "coal", "wood" }, "ore, coal $dw_or wood")]
    public void AListReadsAsASentence(string[] words, string expected)
    {
        Assert.Equal(expected, Text.JoinOr(words));
        Assert.Equal(expected.Replace("$dw_or", "$dw_and"), Text.JoinAnd(words));
    }
}
