/*
Data una lista cronologica di previsioni meteo giornaliere, un giorno è considerato ideale per un'escursione se e solo se:
Non piove (IsRaining == false);
La temperatura è compresa tra 18 e 28 gradi Celsius (inclusi).
La funzione deve restituire la lunghezza della sequenza consecutiva più lunga di giorni ideali. 
Se la lista è vuota o nessun giorno è ideale, restituisce 0.
Esempio:
Input:  [(20, false), (25, false), (19, true), (22, false), (28, false), (18, false), (30, false)]
Output: 3  // giorni (22, false), (28, false), (18, false)
*/

List<(int, bool)> forecast = [(20, false), (25, false), (19, true), (22, false), (28, false), (18, false), (30, false)];

Console.WriteLine(FindLongestGoodWeatherStreak(forecast));

/*
int FindLongestGoodWeatherStreak(List<(int TempCelsius, bool IsRaining)> forecast)
{
    return forecast
    .Where(x => x.IsRaining == false)
    .Where(x => x.TempCelsius >= 18 && x.TempCelsius <= 28)
    .Where((x, i) => forecast[i] )
    .Count();
}
*/
//I tried but failed


int FindLongestGoodWeatherStreak(List<(int TempCelsius, bool IsRaining)> forecast)
{
    int result = 0;
    if (forecast.Count == 0)
    {
        return 0;
    }
    for (var i = 0; i<forecast.Count - 1; i++)
    {
        if (forecast[i].IsRaining == false && forecast[i].TempCelsius >= 18 && forecast[i].TempCelsius <= 28)
        {
            if (forecast[i+1].IsRaining == false && forecast[i].TempCelsius >= 18 && forecast[i].TempCelsius <= 28)
            {
                result++;
            }
            else
            {
                result = 0;
            }
        }
    }
    return result;
}

//questo dovrebbe funzionare 