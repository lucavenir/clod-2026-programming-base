#:sdk MSTest.Sdk@4.5.2

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static FundamentsOfPrograming.solonyshyn_maksym_exam_1;

// 22 — SOLONYSHYN MAKSYM — Traccia D — Esercizio 1
// Adattamento: classe originale con namespace a blocco per ospitare i test.
// Fonte: exams/consegne/d/solonyshyn_maksym_exam_1.cs
namespace FundamentsOfPrograming
{
    public class solonyshyn_maksym_exam_1
    {
        public static List<string> EvaluateEspressoShots(List<(int Seconds, int GramsOut, int TempCelsius)> shots)
        {
            List<string> res = new List<string>();
            foreach (var item in shots)
            {
                if(item.Seconds <= 0 || item.GramsOut <= 0 || (item.TempCelsius < 70 || item.TempCelsius > 105))res.Add("INVALID");  
                else if(item.TempCelsius < 88 || item.TempCelsius > 96)res.Add("BAD_TEMP");
                else if(item.Seconds < 22 || item.GramsOut < 25)res.Add("UNDER_EXTRACTED");
                else if(item.Seconds > 32 || item.GramsOut > 45)res.Add("OVER_EXTRACTED");
                else res.Add("JUST PERFECT");
            }
            return res;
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
// Fonte: exams/consegne/d/solonyshyn_maksym_exam_1.cs
﻿namespace FundamentsOfPrograming;

public class solonyshyn_maksym_exam_1
{
    public static List<string> EvaluateEspressoShots(List<(int Seconds, int GramsOut, int TempCelsius)> shots)
    {
        List<string> res = new List<string>();
        foreach (var item in shots)
        {
            if(item.Seconds <= 0 || item.GramsOut <= 0 || (item.TempCelsius < 70 || item.TempCelsius > 105))res.Add("INVALID");  
            else if(item.TempCelsius < 88 || item.TempCelsius > 96)res.Add("BAD_TEMP");
            else if(item.Seconds < 22 || item.GramsOut < 25)res.Add("UNDER_EXTRACTED");
            else if(item.Seconds > 32 || item.GramsOut > 45)res.Add("OVER_EXTRACTED");
            else res.Add("JUST PERFECT");
        }
        return res;
    }
}
#endif
