#:sdk MSTest.Sdk@4.5.2

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static ConsegnaStudente;

// 11 — GRIZZO ROSSANA — Traccia E — Esercizio 1
// Adattamento: classe contenitore e modificatori public static.
// Codice della consegna e test della traccia E.
// Fonte: exams/consegne/e/grizzo_rossana_exam_1.cs
// Intervento (−2) — Lo sconto per la prima infrazione è alternativo al raddoppio per il libro raro.
public static class ConsegnaStudente
{
    public static List<double> CalculateLibraryFines(List<(int DaysLate, bool IsRareBook, bool IsFirstOffense)> returns)
    {
        List<double> result = [];
        if (returns.Count == 0)
        {
            return result;
        }
        foreach ((int DaysLate, bool IsRareBook, bool IsFirstOffense) in returns)
        {   
            if (DaysLate < 0)
            {
                result.Add(-1.0);
            }
            else if (DaysLate == 0)
            {
                result.Add(0.0);
            }
            else if (DaysLate > 0)
            {
                double total;
                
                //calcolo prezzo totale se minore uguale a 5 gg o di più
                total = DaysLate <= 5?0.50 * DaysLate:0.50 * 5+(1.0 * (DaysLate - 5));
                
                //verifico se libro raro
                total=IsRareBook?total*2:total;

                // verifico se prima multa
                total=!IsRareBook && IsFirstOffense?total*0.5:total;

                result.Add(total);

            }

        }
        return result;
    }
}

[TestClass]
public class Esercizio1Tests
{
    [TestMethod]
    public void LibraryFines_MatchExample()
    {
        var result = CalculateLibraryFines([(0, false, false), (4, false, false), (8, false, true), (6, true, false), (-1, false, false)]);
        CollectionAssert.AreEqual(new double[] { 0.0, 2.0, 2.75, 7.0, -1.0 }, result);
    }

    [TestMethod]
    public void LibraryFines_ChangeRateAfterDayFive()
    {
        var result = CalculateLibraryFines([(1, false, false), (5, false, false), (6, false, false)]);
        CollectionAssert.AreEqual(new double[] { 0.5, 2.5, 3.5 }, result);
    }

    [TestMethod]
    public void LibraryFines_DoubleRareBookFineEvenOnFirstOffense()
    {
        var result = CalculateLibraryFines([(5, true, true), (6, true, true), (5, false, true), (6, false, true)]);
        CollectionAssert.AreEqual(new double[] { 5.0, 7.0, 1.25, 1.75 }, result);
    }

    [TestMethod]
    public void LibraryFines_HandleZeroAndInvalidWithBothFlags()
    {
        var result = CalculateLibraryFines([(0, true, true), (-1, true, true)]);
        CollectionAssert.AreEqual(new double[] { 0.0, -1.0 }, result);
    }

    [TestMethod]
    public void LibraryFines_ReturnEmptyForNoReturns()
    {
        Assert.AreEqual(0, CalculateLibraryFines([]).Count);
    }

}

#if false // Sorgente originale integrale, escluso dalla compilazione dei test.
// Fonte: exams/consegne/e/grizzo_rossana_exam_1.cs

Console.WriteLine(String.Join("\n", CalculateLibraryFines([(0, false, false), (4, false, false), (8, false, true), (6, true, false), (-1, false, false)])));


List<double> CalculateLibraryFines(List<(int DaysLate, bool IsRareBook, bool IsFirstOffense)> returns)
{
    List<double> result = [];
    if (returns.Count == 0)
    {
        return result;
    }
    foreach ((int DaysLate, bool IsRareBook, bool IsFirstOffense) in returns)
    {   
        if (DaysLate < 0)
        {
            result.Add(-1.0);
        }
        else if (DaysLate == 0)
        {
            result.Add(0.0);
        }
        else if (DaysLate > 0)
        {
            double total;
            
            //calcolo prezzo totale se minore uguale a 5 gg o di più
            total = DaysLate <= 5?0.50 * DaysLate:0.50 * 5+(1.0 * (DaysLate - 5));
            
            //verifico se libro raro
            total=IsRareBook?total*2:total;

            // verifico se prima multa
            total=IsFirstOffense?total*0.5:total;

            result.Add(total);

        }

    }
    return result;
}
#endif
