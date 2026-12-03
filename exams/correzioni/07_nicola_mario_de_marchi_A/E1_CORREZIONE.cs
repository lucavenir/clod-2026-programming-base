#:sdk MSTest.Sdk@4.5.2

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static ConsegnaStudente;

// 07 — DE MARCHI NICOLA MARIO — Traccia A — Esercizio 1
// Adattamento: classe contenitore e modificatori public static.
// Fonte: exams/consegne/a/demarchi_nicolamario_exam_1.cs
public static class ConsegnaStudente
{
    public static List<double> CalculateCinemaTicketPrices(List<(int Age, bool IsStudent, bool IsWeekend)> requests)
    {
        List<double> result = [];
        foreach(var (Age, IsStudent, IsWeekend) in requests)
        {
            if (Age < 0)
            {
                result.Add(-1.0);
            }else if (Age<12)
            {
                result.Add(IsWeekend ? 5.0 +1.5 : 5.0);
            }else if(Age>= 65)
            {
                result.Add(IsWeekend ? 6.0 +1.5 : 6.0);
            }else if (IsStudent)
            {
                result.Add(IsWeekend ? 7.5 +1.5 : 7.5);
            }
            else
            {
                result.Add(IsWeekend ? 10.0 +1.5 : 10.0);
            }
        }
        return result;
    }
}

[TestClass]
public class Esercizio1Tests
{
    [TestMethod]
    public void CinemaPrices_MatchExample()
    {
        var result = CalculateCinemaTicketPrices([(10, false, false), (22, true, true), (70, false, true), (-3, false, false)]);
        CollectionAssert.AreEqual(new double[] { 5.0, 9.0, 7.5, -1.0 }, result);
    }

    [TestMethod]
    public void CinemaPrices_UseAgeBoundaries()
    {
        var result = CalculateCinemaTicketPrices([(0, true, false), (11, true, false), (12, false, false), (12, true, false),
             (64, true, false), (64, false, false), (65, true, false)]);
        CollectionAssert.AreEqual(new double[] { 5.0, 5.0, 10.0, 7.5, 7.5, 10.0, 6.0 }, result);
    }

    [TestMethod]
    public void CinemaPrices_ApplyWeekendFeeToEveryValidAgeGroup()
    {
        var result = CalculateCinemaTicketPrices([(11, true, true), (12, false, true), (64, true, true), (65, true, true)]);
        CollectionAssert.AreEqual(new double[] { 6.5, 11.5, 9.0, 7.5 }, result);
    }

    [TestMethod]
    public void CinemaPrices_KeepInvalidPriceWithWeekendAndStudentFlags()
    {
        var result = CalculateCinemaTicketPrices([(-1, true, true)]);
        CollectionAssert.AreEqual(new double[] { -1.0 }, result);
    }

    [TestMethod]
    public void CinemaPrices_ReturnEmptyForNoRequests()
    {
        Assert.AreEqual(0, CalculateCinemaTicketPrices([]).Count);
    }

}

#if false // Sorgente originale integrale, escluso dalla compilazione dei test.
// Fonte: exams/consegne/a/demarchi_nicolamario_exam_1.cs
List<(int Age, bool IsStudent, bool IsWeekend)> Input = [(10, false, false), (22, true, true), (70, false, true), (-3, false, false)];

List<double> result = CalculateCinemaTicketPrices(Input);
Console.WriteLine(string.Join("\n" , result));

List<double> CalculateCinemaTicketPrices(List<(int Age, bool IsStudent, bool IsWeekend)> requests)
{
    List<double> result = [];
    foreach(var (Age, IsStudent, IsWeekend) in requests)
    {
        if (Age < 0)
        {
            result.Add(-1.0);
        }else if (Age<12)
        {
            result.Add(IsWeekend ? 5.0 +1.5 : 5.0);
        }else if(Age>= 65)
        {
            result.Add(IsWeekend ? 6.0 +1.5 : 6.0);
        }else if (IsStudent)
        {
            result.Add(IsWeekend ? 7.5 +1.5 : 7.5);
        }
        else
        {
            result.Add(IsWeekend ? 10.0 +1.5 : 10.0);
        }
    }
    return result;
}
#endif
