

List <(int TempCelsius, bool IsRaining)> input =  [(20, false), (25, false), (19, true), (22, false), (28, false), (18, false), (30, false)];

System.Console.WriteLine(string.Join("\n", FindLongestGoodWeatherStreak(input)));


int FindLongestGoodWeatherStreak(List<(int TempCelsius, bool IsRaining)> forecast)
{
    
    var streak =  0;
    var maxstreak = 0;

    foreach (var element in forecast)
    {

        if (element.IsRaining == false && element.TempCelsius<=28 && element.TempCelsius>=18)
        {
            streak++;

            if (streak > maxstreak)
            maxstreak = streak;
        }

        else 
        streak = 0;
        
    }

    return maxstreak;


}
