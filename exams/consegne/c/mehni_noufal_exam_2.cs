
Console.WriteLine(FindLongestGoodWeatherStreak([(20, false), (25, false), (19, true), (22, false), (28, false), (18, false), (30, false)]));
int FindLongestGoodWeatherStreak(List<(int TempCelsius, bool IsRaining)> forecast)
{
    int result=0;
    foreach(var ( TempCelsius,IsRaining) in forecast)
    {
        if(TempCelsius>=18 && TempCelsius<=28 && IsRaining == false)
        {
            result++;
            
        }
    }
    return result;
}
