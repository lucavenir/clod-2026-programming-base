#:sdk MSTest.Sdk@4.5.2

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static ConsegnaStudente;

// 16 — NARDER ALBERTO — Traccia D — Esercizio 1
// Adattamento: classe contenitore e modificatori public static.
// Fonte: exams/consegne/d/esame_1.cs
// Intervento (−3) — Le regole già scritte per una singola estrazione ora producono una voce per ogni estrazione.
// Intervento (−1) — Ripristinato lo spazio in JUST PERFECT.
public static class ConsegnaStudente
{
    public static List<string> EvaluateEspressoShots(List<(int Seconds, int GramsOut, int TempCelsius)> shots)

    {
        List<string> result = [];
        foreach (var element in shots)
        {
            result.Add(ClassifyShot(element));
        }
        return result;
    }

    private static string ClassifyShot((int Seconds, int GramsOut, int TempCelsius) element)
    {
        if(element.Seconds <= 0 || element.GramsOut <= 0 || element.TempCelsius < 70 || element.TempCelsius > 105)

            return "INVALID";

        if(element.TempCelsius < 88 || element.TempCelsius > 96)

            return "BAD_TEMP";

        if(element.Seconds < 22 || element.GramsOut < 25)

            return "UNDER_EXTRACTED";

        if(element.Seconds > 32 || element.GramsOut > 45)

            return "OVER_EXTRACTED";

        else
        {
            return "JUST PERFECT";
        }

    }
}

[TestClass]
public class Esercizio1Tests
{
    [TestMethod]
    public void EspressoShots_MatchExample()
    {
        var result = EvaluateEspressoShots([(27, 36, 93), (18, 30, 92), (35, 40, 91), (26, 35, 84), (0, 30, 92)]);
        CollectionAssert.AreEqual(new string[] { "JUST PERFECT", "UNDER_EXTRACTED", "OVER_EXTRACTED", "BAD_TEMP", "INVALID" }, result);
    }

    [TestMethod]
    public void EspressoShots_CheckTemperatureBoundaries()
    {
        var result = EvaluateEspressoShots([(27, 36, 69), (27, 36, 70), (27, 36, 87), (27, 36, 88),
             (27, 36, 96), (27, 36, 97), (27, 36, 105), (27, 36, 106)]);
        CollectionAssert.AreEqual(new string[] { "INVALID", "BAD_TEMP", "BAD_TEMP", "JUST PERFECT",
                "JUST PERFECT", "BAD_TEMP", "BAD_TEMP", "INVALID" }, result);
    }

    [TestMethod]
    public void EspressoShots_CheckTimeAndGramsIndependently()
    {
        var result = EvaluateEspressoShots([(21, 30, 93), (27, 24, 93), (22, 25, 93), (32, 45, 93), (33, 30, 93), (27, 46, 93)]);
        CollectionAssert.AreEqual(new string[] { "UNDER_EXTRACTED", "UNDER_EXTRACTED", "JUST PERFECT", "JUST PERFECT", "OVER_EXTRACTED", "OVER_EXTRACTED" }, result);
    }

    [TestMethod]
    public void EspressoShots_RespectPriorityOfOverlappingRules()
    {
        var result = EvaluateEspressoShots([(0, 46, 70), (33, 0, 105), (-1, 30, 93), (27, -1, 93), (21, 30, 87),
             (33, 46, 97), (21, 46, 93), (33, 24, 93)]);
        CollectionAssert.AreEqual(new string[] { "INVALID", "INVALID", "INVALID", "INVALID", "BAD_TEMP",
                "BAD_TEMP", "UNDER_EXTRACTED", "UNDER_EXTRACTED" }, result);
    }

    [TestMethod]
    public void EspressoShots_ReturnEmptyForNoShots()
    {
        Assert.AreEqual(0, EvaluateEspressoShots([]).Count);
    }

}

#if false // Sorgente originale integrale, escluso dalla compilazione dei test.
// Fonte: exams/consegne/d/esame_1.cs
// Scrivi la funzione:
// List<string> EvaluateEspressoShots(List<(int Seconds, int GramsOut, int TempCelsius)> shots)
// La funzione riceve una lista di estrazioni di caffè espresso e restituisce una nuova lista di etichette di valutazione, nello stesso ordine,
// applicando le seguenti regole in ordine di priorità:
// Se Seconds <= 0 oppure GramsOut <= 0 oppure TempCelsius < 70 oppure TempCelsius > 105 → "INVALID".
// Se TempCelsius < 88 oppure TempCelsius > 96 → "BAD_TEMP".
// Se Seconds < 22 oppure GramsOut < 25 → "UNDER_EXTRACTED".
// Se Seconds > 32 oppure GramsOut > 45 → "OVER_EXTRACTED".
// In tutti gli altri casi → "JUST PERFECT".

List<string> EvaluateEspressoShots(List<(int Seconds, int GramsOut, int TempCelsius)> shots)

{
    foreach(var element in shots)
    {
        if(element.Seconds <= 0 || element.GramsOut <= 0 || element.TempCelsius < 70 || element.TempCelsius > 105)
        
            return "INVALID";
        
        if(element.TempCelsius < 88 || element.TempCelsius > 96)
        
            return "BAD_TEMP";
        
        if(element.Seconds < 22 || element.GramsOut < 25)
        
            return "UNDER_EXTRACTED";
        
        if(element.Seconds > 32 || element.GramsOut > 45)
        
            return "OVER_EXTRACTED";
        
        else
        {
            return "JUST_PERFECT";
        }

    }
}

    
#endif
