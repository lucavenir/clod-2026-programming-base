#:sdk MSTest.Sdk@4.5.2

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static ConsegnaStudente;

// 24 — TEGON MOIRA — Traccia F — Esercizio 1
// Adattamento: classe contenitore e modificatori public static.
// Fonte: exams/consegne/f/tegon_moira_exam_1.cs
public static class ConsegnaStudente
{
    public static List<string> ClassifyCheeseBatches(List<(int AgingMonths, double HumidityPercent, bool HasDefects)> batches)
    {
        List<string> result = [];

        foreach(var (AgingMonths, HumidityPercent, HasDefects) in batches)
        {
            if( AgingMonths < 0 || HumidityPercent < 0 || HumidityPercent > 100 ) result.Add("INVALID");
            else if (HasDefects == true) result.Add("REJECTED");
            else if (AgingMonths >= 24 && HumidityPercent >= 75.0 && HumidityPercent <= 85.0) result.Add("RISERVA");
            else if(AgingMonths >= 12) result.Add("STAGIONATO");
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
// Fonte: exams/consegne/f/tegon_moira_exam_1.cs
// TEST
// empty list:     [] OK
Console.WriteLine(ClassifyCheeseBatches([]));

// non-empty list:    OK
List<(int, double, bool)> input =  [
    (30, 80.0, false),
    (18, 70.0, false),
    (6,  82.0, false),
    (28, 80.0, true),
    (-2, 80.0, false)
    ];
Console.WriteLine(string.Join(", ", ClassifyCheeseBatches(input)));


// IMPLEMENTATION
List<string> ClassifyCheeseBatches(List<(int AgingMonths, double HumidityPercent, bool HasDefects)> batches)
{
    List<string> result = [];

    foreach(var (AgingMonths, HumidityPercent, HasDefects) in batches)
    {
        if( AgingMonths < 0 || HumidityPercent < 0 || HumidityPercent > 100 ) result.Add("INVALID");
        else if (HasDefects == true) result.Add("REJECTED");
        else if (AgingMonths >= 24 && HumidityPercent >= 75.0 && HumidityPercent <= 85.0) result.Add("RISERVA");
        else if(AgingMonths >= 12) result.Add("STAGIONATO");
        else result.Add("FRESCO");
    }

    return result;
}
#endif
