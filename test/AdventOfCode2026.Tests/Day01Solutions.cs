namespace AdventOfCode2026.Tests;

using AdventOfCode2026.Day01;
using AdventOfCode2026.Inputs;
using FluentAssertions;

public class Day01Solutions
{
    [Fact]
    public void Puzzle1_IdentifyProducts()
    {
        Inventory inventory = new(Input.Day01);

        inventory.MostCommonProducts.Should().Be(36376469);
        inventory.LeastCommonProducts.Should().Be(284762202);
    }

    public const string Example =
"""
57
57
55
57
76
78
57
45
43
78
43
76
43
78
57
45
57
76
43
43
76
""";

    [Fact]
    public void Inventory_IdentifiesProductsCorrectly()
    {
        var inventory = new Inventory(Example);

        inventory.MostCommonProducts.Should().Be(186276);
        inventory.LeastCommonProducts.Should().Be(193050);
    }
}
