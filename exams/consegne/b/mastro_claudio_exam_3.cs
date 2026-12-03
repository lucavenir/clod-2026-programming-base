Dictionary<string, List<string>> GroupAvailableVinylsByGenre
(List<(string Title, string Genre, int Stock)> catalog)
{
    var result = new Dictionary<string, List<string>>();

    foreach (var (Title, Genre, Stock) in catalog)
    {
        string cleanGenre = Genre.Trim().ToUpper();
           
        if (Stock > 0)
        {
            if (!result.ContainsKey(cleanGenre))
            {
                result.Add(cleanGenre, []);
            }

            string newTitle;
            if (Stock == 1)
            {
                newTitle = Title.Trim() + " [ULTIMA COPIA] ";
            }
            else
            {
                newTitle = Title.Trim() + " (" + Stock + " copie) ";
            }
            
            result[cleanGenre].Add(newTitle);
        }
    }

    return result;
}