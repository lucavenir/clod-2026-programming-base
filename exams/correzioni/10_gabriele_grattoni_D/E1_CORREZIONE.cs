#:sdk MSTest.Sdk@4.5.2

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static ConsegnaStudente;

// 10 — GRATTONI GABRIELE — Traccia D — Esercizio 1
// Adattamento: classe contenitore e modificatori public static.
// Fonte: exams/consegne/d/Grattoni_Gabriele_exam_1.cs
public static class ConsegnaStudente
{
    public static List<string> EvaluateEspressoShots(List<(int Seconds, int GramsOut, int TempCelsius)> shots)
    {
        List<string> result = [];

        foreach (var (Seconds, GramsOut, TempCelsius) in shots)
        {
            if (Seconds <= 0 || GramsOut <= 0 || TempCelsius < 70 || TempCelsius > 105)

                result.Add("INVALID");

            else if (TempCelsius < 88 || TempCelsius > 96)

                result.Add("BAD_TEMP");

            else if (Seconds < 22 || GramsOut < 25)

                result.Add("UNDER_EXTRACTED");

            else if (Seconds > 32 || GramsOut > 45)

                result.Add("OVER_EXTRACTED");


            else

                result.Add("JUST PERFECT");

        }


        return result;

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
// Fonte: exams/consegne/d/Grattoni_Gabriele_exam_1.cs

List<(int Seconds, int GramsOut, int TempCelsius)> input =
[(27, 36, 93), (18, 30, 92), (35, 40, 91), (26, 35, 84), (0, 30, 92)];


System.Console.WriteLine(string.Join(", ", EvaluateEspressoShots(input)));

List<string> EvaluateEspressoShots(List<(int Seconds, int GramsOut, int TempCelsius)> shots)
{
    List<string> result = [];

    foreach (var (Seconds, GramsOut, TempCelsius) in shots)
    {
        if (Seconds <= 0 || GramsOut <= 0 || TempCelsius < 70 || TempCelsius > 105)

            result.Add("INVALID");

        else if (TempCelsius < 88 || TempCelsius > 96)

            result.Add("BAD_TEMP");

        else if (Seconds < 22 || GramsOut < 25)

            result.Add("UNDER_EXTRACTED");

        else if (Seconds > 32 || GramsOut > 45)

            result.Add("OVER_EXTRACTED");


        else

            result.Add("JUST PERFECT");

    }


    return result;

}
#endif
