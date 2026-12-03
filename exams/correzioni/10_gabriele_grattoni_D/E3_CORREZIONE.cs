#:sdk MSTest.Sdk@4.5.2

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static ConsegnaStudente;

// 10 — GRATTONI GABRIELE — Traccia D — Esercizio 3
// Adattamento: classe contenitore e modificatori public static.
// Fonte: exams/consegne/d/Grattoni_Gabriele_exam_3.cs
public static class ConsegnaStudente
{
    public static List<string> DetectHardBrakings(List<(string Time, int SpeedKmh)> telemetry)
    {

        List<string> result = [];

        if (telemetry.Count < 2)
            return result;

        for (int i = 1; i < telemetry.Count; i++)
        {
            if (telemetry[i - 1].SpeedKmh - telemetry[i].SpeedKmh >= 15)
                result.Add(telemetry[i].Time);

        }

        return result;

    }
}

[TestClass]
public class Esercizio3Tests
{
    [TestMethod]
    public void HardBrakings_MatchExample()
    {
        var result = DetectHardBrakings([("09:00", 30), ("09:01", 28), ("09:02", 10), ("09:03", 25), ("09:04", 10)]);
        CollectionAssert.AreEqual(new string[] { "09:02", "09:04" }, result);
    }

    [TestMethod]
    public void HardBrakings_IncludeExactly15AndConsecutiveBrakings()
    {
        var result = DetectHardBrakings([("09:00", 60), ("09:01", 45), ("09:02", 30), ("09:03", 16), ("09:04", 0)]);
        CollectionAssert.AreEqual(new string[] { "09:01", "09:02", "09:04" }, result);
    }

    [TestMethod]
    public void HardBrakings_IgnoreAccelerationAndSmallerDrops()
    {
        Assert.AreEqual(0, DetectHardBrakings([("09:00", 10), ("09:01", 40), ("09:02", 26), ("09:03", 12), ("09:04", 12)]).Count);
    }

    [TestMethod]
    public void HardBrakings_ReturnEmptyForSingleReading()
    {
        Assert.AreEqual(0, DetectHardBrakings([("09:00", 30)]).Count);
    }

    [TestMethod]
    public void HardBrakings_ReturnEmptyForNoReadings()
    {
        Assert.AreEqual(0, DetectHardBrakings([]).Count);
    }
}

#if false // Sorgente originale integrale, escluso dalla compilazione dei test.
// Fonte: exams/consegne/d/Grattoni_Gabriele_exam_3.cs
List<(string Time, int SpeedKmh)> telemetry = [("09:00", 30), ("09:01", 28), ("09:02", 10), ("09:03", 25), ("09:04", 10)];

System.Console.WriteLine(string.Join(", ", DetectHardBrakings(telemetry)));

List<string> DetectHardBrakings(List<(string Time, int SpeedKmh)> telemetry)
{

    List<string> result = [];

    if (telemetry.Count < 2)
        return result;

    for (int i = 1; i < telemetry.Count; i++)
    {
        if (telemetry[i - 1].SpeedKmh - telemetry[i].SpeedKmh >= 15)
            result.Add(telemetry[i].Time);

    }

    return result;

}
#endif
