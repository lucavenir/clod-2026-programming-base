Dictionary<string, (int CurrentCopies, int MaxCopies)> elements = [];
elements["Il Nome della Rosa"] = (1, 21);
elements["Dune"] = (15, 20);
elements["1984"] = (5, 20);
elements["Guida Galattica"] = (0, 10);

var res = FindLowStockBooks(elements);
Console.WriteLine(string.Join("\n", res));

Dictionary<string, double> FindLowStockBooks(
    Dictionary<string, (int CurrentCopies, int MaxCopies)> inventory
    )
{
    Dictionary<string, double> results = [];
    foreach (var item in inventory)
    {
        if (item.Value.MaxCopies > 0 && item.Value.CurrentCopies <= .25 * item.Value.MaxCopies)
        {
            results[item.Key] = 100.0 * item.Value.CurrentCopies / item.Value.MaxCopies;
        }
    }
    return results;
}
