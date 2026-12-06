using AdventOfCode2026.Day03;

namespace AdventOfCode2026.Tests;

public class Day03Solutions
{
    [Fact]
    public void Puzzle1_FarmCountsSquares()
    {
        new Farm(Input.Day03).Squares().Should().Be(380);
    }

    public const string Example1 =
"""
#...#
.....
.....
.....
#...#
""";

    public const string Example2 =
"""
.#..#
.....
.....
.#..#
.....
""";

    public const string Example3 =
"""
.....
.....
.##..
.##..
.....
""";

    public const string Example4 =
"""
#.###
.##.#
##.##
.#.#.
.##.#
""";

    public const string Example5 =
"""
#..#
.##.
.##.
#..#
""";

    public const string Example6 =
"""
#...#
.....
..#.#
.....
#.#.#
""";

    public const string Example7 =
"""
#...#..
.......
..#...#
.......
#...#..
.......
..#...#
""";

    public const string Example8 =
"""
.##..
.##.#
.....
#.##.
..##.
""";

    public const string Example9 =
"""
#.#.#
.....
#.#.#
.....
#.#.#
""";

    public const string Example10 =
"""
#####
#####
#####
#####
#####
""";

    [Theory]
    [InlineData(Example1, 1)]
    [InlineData(Example2, 1)]
    [InlineData(Example3, 1)]
    [InlineData(Example4, 1)]
    [InlineData(Example5, 2)]
    [InlineData(Example6, 2)]
    [InlineData(Example7, 2)]
    [InlineData(Example8, 2)]
    [InlineData(Example9, 5)]
    [InlineData(Example10, 30)]
    public void Farm_CountsSquares(string input, int expectedSquares)
    {
        new Farm(input).Squares().Should().Be(expectedSquares);
    }
}