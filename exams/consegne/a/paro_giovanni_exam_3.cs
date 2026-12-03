List<(string Player, string Guild, int Points, bool IsDisqualified)> matches=[("Anna", "Lupi", 10, false), ("Marco", "Lupi", 5, true), ("Luca", "Corvi", -3, false), ("Sara", "Lupi", 8, false), ("Paolo", "Orsi", 12, false)];

Dictionary<string,int> result = CalculateGuildScores(matches);
Console.WriteLine(string.Join("\n", result));

Dictionary<string, int> CalculateGuildScores(List<(string Player, string Guild, int Points, bool IsDisqualified)> matches)
{
    Dictionary<string, int> result =[];
    foreach (var (Player, Guild, Points, IsDisqualified) in matches)
    {
        if (!IsDisqualified && Points >= 0)                   //per raggruppare tutti i cognomi uguale dovrei fare un cointainsKey() ma non me lo da
        {
            result[Guild]=Points;
        }
        else if (Points < 0)
        {
            
        }
        else
        {
            result[Guild]+=Points;
        }
    }
    return result;
}