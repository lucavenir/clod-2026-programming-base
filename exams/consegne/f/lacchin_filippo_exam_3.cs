
using System.ComponentModel.Design;
using System.IO.Pipelines;
using System.Security.Cryptography.X509Certificates;

Dictionary<string, (int CurrentCopies, int MaxCopies)> prova1 = { "Il Nome della Rosa", (4, 20), "Dune", (15, 20), "1984", (5, 20), "Guida Galattica", (0, 10)};

Dictionary<string, double> result = FindLowStockBooks(prova1);
foreach(var coppia in result)
{
 Console.WriteLine($"{coppia.Key} = {coppia.Value}");
}
Dictionary<string, double> FindLowStockBooks(
    Dictionary<string, (int CurrentCopies, int MaxCopies)> inventory)
{

    return inventory
    .Where(x =>
    {
        var (CurrentCopies, MaxCopies) = x.Value;
        var(100.0*currentCopies)/MaxCopies;
        return x < .25;
    })
    .GroupBy(g => g.Title)
    .ToDictionary(
        K => K.Key,
        K => Select(x => x.Value).ToList()
    );
}