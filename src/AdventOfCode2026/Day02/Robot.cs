namespace AdventOfCode2026.Day02;

public class Robot(IEnumerable<char> program)
{
    public Waypoint Position { get; private set; } = Waypoint.r;

    public List<Waypoint> Program { get; } = [.. program.Select(c => Enum.Parse<Waypoint>($"{c}"))];

    public int Index { get; private set; } = 0;

    public static int Distance(Waypoint start, Waypoint destination) => destination > start
        ? destination - start
        : destination + 6 - start;

    public static IEnumerable<char> Rearrange(string program)
    {
        return program.OrderByDescending(c => c == 'r' ? 7 : (int)Enum.Parse<Waypoint>($"{c}"));
    }

    public int Step()
    {
        Index++;
        var destination = Program[Index];
        var distance = Distance(Position, destination);
        Position = destination;
        return distance;
    }

    public long Walk()
    {
        return Program.Aggregate((distance: 0L, pos: Waypoint.r), (state, destination) => (state.distance + Distance(state.pos, destination), destination), state => state.distance);
    }
}

public enum Waypoint
{
    r = 1, o, y, g, b, v
}
