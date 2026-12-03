#:sdk MSTest.Sdk@4.5.2

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static FundamentsOfPrograming.solonyshyn_maksym_exam_3;

// 22 — SOLONYSHYN MAKSYM — Traccia D — Esercizio 3
// Adattamento: classe originale con namespace a blocco per ospitare i test.
// Fonte: exams/consegne/d/solonyshyn_maksym_exam_3.cs
namespace FundamentsOfPrograming
{
    public class solonyshyn_maksym_exam_3
    {
        public static List<string> DetectHardBrakings(List<(string Time, int SpeedKmh)> telemetry)
        {
            List<string> history = new List<string>();
            var last = -1;
            foreach (var item in telemetry)
            {
                if(last - item.SpeedKmh >= 15 && last != -1)history.Add(item.Time);
                last = item.SpeedKmh;
            }
            return history.Count > 1 ? history : new List<string>();
        }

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
// Fonte: exams/consegne/d/solonyshyn_maksym_exam_3.cs
﻿namespace FundamentsOfPrograming;

public class solonyshyn_maksym_exam_3
{
    public static List<string> DetectHardBrakings(List<(string Time, int SpeedKmh)> telemetry)
    {
        List<string> history = new List<string>();
        var last = -1;
        foreach (var item in telemetry)
        {
            if(last - item.SpeedKmh >= 15 && last != -1)history.Add(item.Time);
            last = item.SpeedKmh;
        }
        return history.Count > 1 ? history : new List<string>();
    }

}
#endif
