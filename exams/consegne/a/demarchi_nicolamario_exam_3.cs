List<(string Player, string Guild, int Points, bool IsDisqualified)> Input =[("Anna", "Lupi", 10, false), ("Marco", "Lupi", 5, true), ("Luca", "Corvi", -3, false), ("Sara", "Lupi", 8, false), ("Paolo", "Orsi", 12, false)];
Dictionary<string,int> result = CalculateGuildScores(Input);

Console.WriteLine(string.Join("\n" , result));

Dictionary<string, int> CalculateGuildScores(List<(string Player, string Guild, int Points, bool IsDisqualified)> matches)
{
    Dictionary<string,int> result = new Dictionary<string, int>();
    foreach(var (Player, Guild, Points, IsDisqualified) in matches)
    {
        if(!IsDisqualified && Points>0){
            if (!result.ContainsKey(Guild))
            {
                result[Guild] = Points;
            }
            else
            {
                result[Guild] += Points;
            }
        }
    }
    return result;
}