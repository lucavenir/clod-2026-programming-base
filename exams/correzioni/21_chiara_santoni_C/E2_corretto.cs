#:sdk MSTest.Sdk@4.5.2

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static ConsegnaStudente;

// 21 — SANTONI CHIARA — Traccia C — Esercizio 2
// Adattamento: classe contenitore e modificatori public static.
// Fonte: exams/consegne/c/Santoni_Chiara_exam_2.cs
// Intervento (−2) — Spostato l’azzeramento sul giorno che interrompe la sequenza.
public static class ConsegnaStudente
{
    public static int FindLongestGoodWeatherStreak(List<(int TempCelsius, bool IsRaining)> forecast)
    {
        int longestStreak = 0;
        int currentStreak = 0;
        foreach(var (TempCelsius, IsRaining) in forecast)
        {
            if (!IsRaining && TempCelsius>=18 && TempCelsius<=28)
            {
                currentStreak++;
            }
            else
            {
                currentStreak = 0;
            }
            if (currentStreak > longestStreak)
            {
                longestStreak = currentStreak;
            }
        }
        return longestStreak;
    }
}

[TestClass]
public class Esercizio2Tests
{
    [TestMethod]
    public void GoodWeatherStreak_MatchesExample()
    {
        Assert.AreEqual(3, FindLongestGoodWeatherStreak([(20, false), (25, false), (19, true), (22, false), (28, false), (18, false), (30, false)]));
    }

    [TestMethod]
    public void GoodWeatherStreak_IsZeroForEmptyForecast()
    {
        Assert.AreEqual(0, FindLongestGoodWeatherStreak([]));
    }

    [TestMethod]
    public void GoodWeatherStreak_IsZeroWhenEveryDayFails()
    {
        Assert.AreEqual(0, FindLongestGoodWeatherStreak([(17, false), (29, false), (23, true)]));
    }

    [TestMethod]
    public void GoodWeatherStreak_IncludesBothTemperatureBoundaries()
    {
        Assert.AreEqual(3, FindLongestGoodWeatherStreak([(18, false), (28, false), (20, false)]));
    }

    [TestMethod]
    public void GoodWeatherStreak_PreservesLongestRunWhenFinalRunIsShorter()
    {
        Assert.AreEqual(3, FindLongestGoodWeatherStreak([(18, false), (19, false), (20, false), (28, true), (21, false)]));
    }

    [TestMethod]
    public void GoodWeatherStreak_CountsLongestRunAtEnd()
    {
        Assert.AreEqual(2, FindLongestGoodWeatherStreak([(22, false), (29, false), (17, false), (20, false), (24, false)]));
    }

    [TestMethod]
    public void GoodWeatherStreak_ResetsOnEachNonIdealDay()
    {
        Assert.AreEqual(1, FindLongestGoodWeatherStreak([(20, false), (17, false), (21, false), (29, false), (22, false), (22, true), (23, false)]));
    }

}

#if false // Sorgente originale integrale, escluso dalla compilazione dei test.
// Fonte: exams/consegne/c/Santoni_Chiara_exam_2.cs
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
#endif
