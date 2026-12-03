#:sdk MSTest.Sdk@4.5.2

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static ConsegnaStudente;

// 12 — LACCHIN FILIPPO — Traccia F — Esercizio 1
// Adattamento: classe contenitore e modificatori public static.
// Fonte: exams/consegne/f/lacchin_filippo_exam_1.cs
// Intervento (−2) — Rese alternative le condizioni per aggiungere una sola categoria.
// Intervento (−2) — La categoria RISERVA ha precedenza su STAGIONATO.
public static class ConsegnaStudente
{
    public static List<string> ClassifyCheeseBatches(List<(int AgingMonths, double HumidityPercent, bool HasDefects)> batches)
    {
        List<string> result = [];

        foreach (var (AgingMonths, HumidityPercent, HasDefects) in batches)
        {
            if (AgingMonths < 0 || HumidityPercent < 0 || HumidityPercent > 100)

                result.Add("INVALID"); // return MAYBE?

            else if (HasDefects == true)

                result.Add("REJECTED");

            else if (AgingMonths >= 24 && (HumidityPercent >= 75.0 && HumidityPercent <= 85.0))

                result.Add("RISERVA");

            else if (AgingMonths >= 12)

                result.Add("STAGIONATO");

            else result.Add("FRESCO");
        }
        return result;
    }
}

[TestClass]
public class Esercizio1Tests
{
    [TestMethod]
    public void CheeseBatches_MatchExample()
    {
        var result = ClassifyCheeseBatches([(30, 80.0, false), (18, 70.0, false), (6, 82.0, false), (28, 80.0, true), (-2, 80.0, false)]);
        CollectionAssert.AreEqual(new string[] { "RISERVA", "STAGIONATO", "FRESCO", "REJECTED", "INVALID" }, result);
    }

    [TestMethod]
    public void CheeseBatches_UseInclusiveAgingAndHumidityThresholds()
    {
        var result = ClassifyCheeseBatches([(11, 80.0, false), (12, 80.0, false), (23, 80.0, false), (24, 75.0, false),
             (24, 85.0, false), (24, 74.99, false), (24, 85.01, false)]);
        CollectionAssert.AreEqual(new string[] { "FRESCO", "STAGIONATO", "STAGIONATO", "RISERVA", "RISERVA", "STAGIONATO", "STAGIONATO" }, result);
    }

    [TestMethod]
    public void CheeseBatches_ValidateHumidityAtZeroAndOneHundred()
    {
        var result = ClassifyCheeseBatches([(0, 0.0, false), (12, 100.0, false), (12, -0.01, false), (12, 100.01, false)]);
        CollectionAssert.AreEqual(new string[] { "FRESCO", "STAGIONATO", "INVALID", "INVALID" }, result);
    }

    [TestMethod]
    public void CheeseBatches_ValidateBeforeRejectingAndRejectBeforeClassifying()
    {
        var result = ClassifyCheeseBatches([(-1, 80.0, true), (24, 101.0, true), (24, 80.0, true), (1, 80.0, true)]);
        CollectionAssert.AreEqual(new string[] { "INVALID", "INVALID", "REJECTED", "REJECTED" }, result);
    }

    [TestMethod]
    public void CheeseBatches_ReturnEmptyForNoBatches()
    {
        Assert.AreEqual(0, ClassifyCheeseBatches([]).Count);
    }

}

#if false // Sorgente originale integrale, escluso dalla compilazione dei test.
// Fonte: exams/consegne/f/lacchin_filippo_exam_1.cs
List<(int, double, bool)> prova1 = [(25, 76.0, false)];
List<(int, double, bool)> prova2 = [(25, 33.9, false)];
List<(int, double, bool)> prova3 = [(25, 33.9, true)];
List<(int, double, bool)> prova4 = [(8, 10.0, false)];
var result = ClassifyCheeseBatches(prova1);
var result1 = ClassifyCheeseBatches(prova2);
var result2 = ClassifyCheeseBatches(prova3);
var result3 = ClassifyCheeseBatches(prova3);
Console.WriteLine(string.Join("\n", result));
Console.WriteLine(string.Join("\n", result1));
Console.WriteLine(string.Join("\n", result2));
Console.WriteLine(string.Join("\n", result3));

List<string> ClassifyCheeseBatches(List<(int AgingMonths, double HumidityPercent, bool HasDefects)> batches)
{
    List<string> result = [];

    foreach (var (AgingMonths, HumidityPercent, HasDefects) in batches)
    {
        if (AgingMonths < 0 || HumidityPercent < 0 || HumidityPercent > 100)

            result.Add("INVALID"); // return MAYBE?

        if (HasDefects == true)

            result.Add("REJECTED");

        if (AgingMonths >= 12)

            result.Add("STAGIONATO");

        if (AgingMonths >= 24 && (HumidityPercent >= 75.0 && HumidityPercent <= 85.0))

            result.Add("RISERVA");

        else result.Add("FRESCO");
    }
    return result;
}

#endif
