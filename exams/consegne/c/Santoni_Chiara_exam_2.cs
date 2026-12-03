int FindLongestGoodWeatherStreak(List<(int TempCelsius, bool IsRaining)> forecast)
{
    int longestStreak = 0;
    int currentStreak = 0;
    foreach(var (TempCelsius, IsRaining) in forecast)
    {
        if (!IsRaining && TempCelsius>=18 && TempCelsius<=28)
        {
            currentStreak++;
        }
        if (currentStreak > longestStreak)
            {
                longestStreak = currentStreak;
            }
        else
        {
            currentStreak = 0;
        }
    }
    return longestStreak;
}
