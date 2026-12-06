namespace AdventOfCode2026.Day03;

public class Farm(string input)
{
    public List<string> Layout { get; } = [.. input.SplitLines()];

    public int Squares()
    {
        var squares = 0;

        for (var row = 0; row < Layout.Count; row++)
        {
            for (var col = 0; col < Layout[0].Length; col++)
            {
                if (Layout[row][col] != '#')
                    continue;

                for (var width = 1; width <= Layout.Count; width++)
                {
                    if (col + width >= Layout.Count || row + width >= Layout.Count)
                        break;

                    if (Layout[row + width][col] == '#' &&
                        Layout[row][col + width] == '#' &&
                        Layout[row + width][col + width] == '#')
                    {
                        squares++;
                    }
                }
            }
        }

        return squares;
    }
}