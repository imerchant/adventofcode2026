namespace AdventOfCode2026.Day01;

public class Inventory
{
    public List<int> Ids { get; }

    public List<(int Id, int Count)> MostCommon { get; }
    public List<(int Id, int Count)> LeastCommon { get; }

    public int MostCommonProducts { get; }
    public int LeastCommonProducts { get; }

    public Inventory(string input)
    {
        Ids = [.. input.SplitLines().Select(int.Parse)];

        List<(int Id, int Count)> counts = [.. Ids
            .Distinct()
            .Select(x => (Id: x, Count: Ids.Count(y => y == x)))
            .OrderByDescending(x => x.Count)];

        MostCommon = counts.Take(3).ToList();
        LeastCommon = [counts[^1], counts[^2], counts[^3]];

        MostCommonProducts = MostCommon.Aggregate(1, (product, id) => product * id.Id);
        LeastCommonProducts = LeastCommon.Aggregate(1, (product, id) => product * id.Id);
    }
}