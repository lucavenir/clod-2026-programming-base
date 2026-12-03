#:sdk MSTest.Sdk@4.5.2

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static ConsegnaStudente;

// 03 — CALÒ CAMILLA — Traccia C — Esercizio 2
// Adattamento: classe contenitore e modificatori public static.
// Fonte: exams/consegne/c/calo_camilla_exam_2.cs
public static class ConsegnaStudente
{
    public static int FindLongestGoodWeatherStreak(List<(int TempCelsius, bool IsRaining)> forecast)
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
// Fonte: exams/consegne/c/calo_camilla_exam_2.cs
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
#endif
