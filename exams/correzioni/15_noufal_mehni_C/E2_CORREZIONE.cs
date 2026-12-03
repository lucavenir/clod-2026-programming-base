#:sdk MSTest.Sdk@4.5.2

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static ConsegnaStudente;

// 15 — MEHNI NOUFAL — Traccia C — Esercizio 2
// Adattamento: classe contenitore e modificatori public static.
// Fonte: exams/consegne/c/mehni_noufal_exam_2.cs
public static class ConsegnaStudente
{
    public static int FindLongestGoodWeatherStreak(List<(int TempCelsius, bool IsRaining)> forecast)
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
// Fonte: exams/consegne/c/mehni_noufal_exam_2.cs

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
#endif
