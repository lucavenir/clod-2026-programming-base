List<(string Title, string Genre, int Stock)> Input = [("  Kind of Blue ", "jazz", 3), ("Abbey Road", "Rock", 0), ("Dark Side", " rock ", 2), ("A Love Supreme", "JAZZ", 1)];

foreach(var element in GroupAvailableVinylsByGenre(Input))
    Console.WriteLine(element.Key+": ["+string.Join(" ", element.Value)+"]");

Dictionary<string, List<string>> GroupAvailableVinylsByGenre(List<(string Title, string Genre, int Stock)> catalog)
{
    var output = catalog
    .Where(x=>x.Stock>0)
    .Select(x=>new{
        Title = x.Title.Trim(),
        Genere = x.Genre.ToUpper(),
        Copies = x.Stock==1? "[ULTIMA COPIA]": "("+x.Stock.ToString()+" copie)"
    })
    .GroupBy(x=>x.Genere)
    .ToDictionary(x=>x.Key,x=>x.Select(x=>(x.Title, x.Copies).ToString()).ToList())
    ;


    return output;
}