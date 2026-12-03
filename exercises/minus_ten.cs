List<(string Name, int FreeGb, bool IsOnline)> servers = [
  ("web-01", 10, true),
  ("db-01",  5,  false),
  ("web-02", 40, true),
  ("cache-1", 14, true)
];

var almostFull = AlmostFull(servers);
Console.WriteLine(String.Join("\n", almostFull));

var almostFull2 = servers
    .Where(x => x.IsOnline)     // filtro
    .Where(x => x.FreeGb < 15)  // filtro
    .Select(x => x.Name)        // trasformazione
    .ToList()                   // esecuzione!
    ;
Console.WriteLine(String.Join("\n", almostFull2));

List<String> AlmostFull(
    List<(string Name, int FreeGb, bool IsOnline)> input
)
{
    List<string> result = [];
    foreach (var (Name, FreeGb, IsOnline) in input)
    {
        if (IsOnline && FreeGb < 15)
        {
            result.Add(Name);
        }
    }
    return result;
}