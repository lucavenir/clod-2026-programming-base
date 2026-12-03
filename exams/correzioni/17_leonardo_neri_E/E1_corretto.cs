#:sdk MSTest.Sdk@4.5.2

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static ConsegnaStudente;

// 17 — NERI LEONARDO — Traccia E — Esercizio 1
// Adattamento: classe contenitore e modificatori public static.
// Codice della consegna e test della traccia E.
// Fonte: exams/consegne/e/Neri_Leonardo_exam_1.cs
// Intervento (−1) — Attivata la funzione già scritta nei commenti.
// Intervento (−2) — Lo sconto per la prima infrazione è alternativo al raddoppio per il libro raro.
public static class ConsegnaStudente
{
    public static List<double> CalculateLibraryFines(List<(int DaysLate, bool IsRareBook, bool IsFirstOffense)> returns){
        return returns.Select(x => CalculateFines(x.DaysLate, x.IsRareBook, x.IsFirstOffense)).ToList();
    }

    public static double CalculateFines(int DaysLate, bool IsRareBook, bool IsFirstOffense){
        double result = 0.0;
        if(DaysLate < 0){
            return -1;
        }else if(DaysLate == 0){
            return 0.0;
        }else if(DaysLate <= 5){
            result = DaysLate * 0.5;
        }else{
            result = DaysLate - 2.5;
        }
        if (IsRareBook){
            result *= 2;
        }
        else if (IsFirstOffense){
            result /= 2;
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
// Fonte: exams/consegne/e/Neri_Leonardo_exam_1.cs
// List<(int, bool ,bool)> returns = [(0, false, false), (4, false, false), (8, false, true), (6, true, false), (-1, false, false), (5,false, false)];

// Console.WriteLine(String.Join(", ",CalculateLibraryFines(returns)));

// List<double> CalculateLibraryFines(List<(int DaysLate, bool IsRareBook, bool IsFirstOffense)> returns){
//     return returns.Select(x => CalculateFines(x.DaysLate, x.IsRareBook, x.IsFirstOffense)).ToList();
// }

double CalculateFines(int DaysLate, bool IsRareBook, bool IsFirstOffense){
    double result = 0.0;
    if(DaysLate < 0){
        return -1;
    }else if(DaysLate == 0){
        return 0.0;
    }else if(DaysLate <= 5){
        result = DaysLate * 0.5;
    }else{
        result = DaysLate - 2.5;
    }
    if (IsRareBook){
        result *= 2;
    }
    if (IsFirstOffense){
        result /= 2;
    }
    return result;
}
#endif
