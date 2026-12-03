#:sdk MSTest.Sdk@4.5.2

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static ConsegnaStudente;

// 23 — SPINA MATTEO — Traccia E — Esercizio 1
// Adattamento: classe contenitore e modificatori public static.
// Codice della consegna e test della traccia E.
// Fonte: exams/consegne/e/spina_matteo_exam_1.cs
// Intervento (−2) — Lo sconto per la prima infrazione è alternativo al raddoppio per il libro raro.
public static class ConsegnaStudente
{
    public static List<double> CalculateLibraryFines(List<(int DaysLate, bool IsRareBook, bool IsFirstOffense)> returns)
    {
       return returns.Select(r => CalculateBookFine(r.DaysLate, r.IsRareBook, r.IsFirstOffense)).ToList(); 
    }

    public static double CalculateBookFine(int DaysLate, bool IsRareBook, bool IsFirstOffense)
    {
        if (DaysLate < 0)
        {
            return -1.0;
        }
        if (DaysLate == 0)
        {
            return 0.0;
        }

        double fine = 0.0;
        for (int day = 1; day <= DaysLate; day++)
        {
            if (day <= 5)
            {
                fine += 0.5;
            }
            else
            {
                fine += 1.0;
            }
        }

        if (IsRareBook)
        {
            fine *= 2;
        }
        else if (IsFirstOffense)
        {
            fine *= 0.5;
        }
        return fine;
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
// Fonte: exams/consegne/e/spina_matteo_exam_1.cs
// spina_matteo_exam_1.cs

// Scrivi la funzione:
// List<double> CalculateLibraryFines(List<(int DaysLate, bool IsRareBook, bool IsFirstOffense)> returns)

// La funzione riceve una lista di restituzioni di libri e restituisce una nuova
//  lista con la multa in Euro per ciascuna restituzione, nello stesso ordine, secondo queste regole:
// Se DaysLate < 0 → la multa è -1.0 (dato non valido).
// Se DaysLate == 0 → la multa è 0.0.

// Calcolo base per i giorni di ritardo:
// Fino a 5 giorni compresi: 0.50€/giorno.
// Oltre 5 giorni: primi 5 giorni a 0.50€/giorno (2.50€), più 1.00€ per ogni giorno oltre il 5°.

// Modificatori (non cumulabili, su restituzioni valide):
// se IsRareBook == true la multa base raddoppia (* 2); altrimenti, 
// se IsFirstOffense == true, la multa base si dimezza (* 0.5).

// Esempio:
// Input:  [(0, false, false), (4, false, false), (8, false, true), (6, true, false), (-1, false, false)]
// Output: [0.0, 2.0, 2.75, 7.0, -1.0]

List<double> CalculateLibraryFines(List<(int DaysLate, bool IsRareBook, bool IsFirstOffense)> returns)
{
   return returns.Select(r => CalculateBookFine(r.DaysLate, r.IsRareBook, r.IsFirstOffense)).ToList(); 
}

double CalculateBookFine(int DaysLate, bool IsRareBook, bool IsFirstOffense)
{
    if (DaysLate < 0)
    {
        return -1.0;
    }
    if (DaysLate == 0)
    {
        return 0.0;
    }

    double fine = 0.0;
    for (int day = 1; day <= DaysLate; day++)
    {
        if (day <= 5)
        {
            fine += 0.5;
        }
        else
        {
            fine += 1.0;
        }
    }

    if (IsRareBook)
    {
        fine *= 2;
    }
    if (IsFirstOffense)
    {
        fine *= 0.5;
    }
    return fine;
}

List<(int DaysLate, bool IsRareBook, bool IsFirstOffense)> input =
    [(0, false, false), (4, false, false), (8, false, true), (6, true, false), (-1, false, false)];
List<double> output = [0.0, 2.0, 2.75, 7.0, -1.0];

Console.WriteLine(string.Join(" | ", CalculateLibraryFines(input)));
#endif
