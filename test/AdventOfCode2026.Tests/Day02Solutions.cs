using AdventOfCode2026.Day02;

namespace AdventOfCode2026.Tests;

public class Day02Solutions
{
    [Fact]
    public void Puzzle1_RobotWalksCorrectly()
    {
        new Robot(Input.Day02).Walk().Should().Be(3625L);

        new Robot(Robot.Rearrange(Input.Day02)).Walk().Should().Be(6007L);
    }

    [Theory]
    [InlineData(Waypoint.r, Waypoint.o, 1)]
    [InlineData(Waypoint.v, Waypoint.v, 6)]
    [InlineData(Waypoint.v, Waypoint.r, 1)]
    [InlineData(Waypoint.b, Waypoint.g, 5)]
    [InlineData(Waypoint.r, Waypoint.v, 5)]
    public void Robot_CalculatesDistanceCorrectly(Waypoint start, Waypoint destination, int expectedDistance)
    {
        Robot.Distance(start, destination).Should().Be(expectedDistance);
    }

    [Theory]
    [InlineData("roygbv", 11)]
    [InlineData("vbgyor", 30)]
    [InlineData("vvvvvv", 35)]
    [InlineData("obbvb", 16)]
    public void Robot_WalksCorrectly(string program, int expectedDistance)
    {
        new Robot(program).Walk().Should().Be(expectedDistance);
    }

    [Theory]
    [InlineData("vrvbvg", 33)]
    public void Robot_RearrangesCorrectly(string program, int expectedDistance)
    {
        var rearranged = Robot.Rearrange(program);
        new Robot(rearranged).Walk().Should().Be(expectedDistance);
    }
}
