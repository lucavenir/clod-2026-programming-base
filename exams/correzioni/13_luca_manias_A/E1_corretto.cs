#:sdk MSTest.Sdk@4.5.2

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static ConsegnaStudente;

// 13 — MANIAS LUCA — Traccia A — Esercizio 1
// Adattamento: classe contenitore e modificatori public static.
// Fonte: exams/consegne/a/Manias_Luca_Exam_1.cs
// Intervento (−2) — Il prezzo è calcolato solo nel ramo per le età valide.
public static class ConsegnaStudente
{
    public static List<double> CalculateCinemaTicketPrices(List<(int Age, bool IsStudent, bool IsWeekend)> requests)
    {
        var ticketPrices = new List<double>();
        foreach (var richiesta in requests)
        {
            int age = richiesta.Age;
            if (age < 0)
            {
                ticketPrices.Add(-1.0);
            }
            else
            {
                double ticketPrice = 0.0;
                if (age < 12)
                {
                    ticketPrice = ticketPrice + 5.00;
                }
                else if (age >= 65)
                {
                    ticketPrice = ticketPrice + 6.00;
                }
                else
                {
                    if (richiesta.IsStudent)
                    {
                        ticketPrice = ticketPrice + 7.50;
                    }
                    else 
                    {
                        ticketPrice = ticketPrice + 10.00;
                    }
                }
                if (richiesta.IsWeekend)
                {
                    ticketPrice = ticketPrice + 1.50;
                }
                ticketPrices.Add(ticketPrice);
            }
        }
        return ticketPrices;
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
// Fonte: exams/consegne/a/Manias_Luca_Exam_1.cs
/*
Esercizio 1 (25 Punti) — Biglietteria del Cinema

La funzione riceve una lista di richieste di biglietti e restituisce 
una nuova lista contenente il prezzo in Euro calcolato per ciascuna richiesta, 
nello stesso ordine, secondo queste regole:

Se Age < 0 → il prezzo è -1.0 (richiesta non valida).
Se Age < 12 → prezzo base 5.00€.
Se Age >= 65 → prezzo base 6.00€.
In tutti gli altri casi (12 <= Age < 65): prezzo base 7.50€ se IsStudent == true, altrimenti 10.00€.
Se la richiesta è valida (Age >= 0) e IsWeekend == true, si aggiunge un supplemento fisso di 1.50€ al prezzo base.
*/

static List<double> CalculateCinemaTicketPrices(List<(int Age, bool IsStudent, bool IsWeekend)> requests)
{
    var ticketPrices = new List<double>();
    foreach (var richiesta in requests)
    {
        int age = richiesta.Age;
        if (age < 0)
        {
            ticketPrices.Add(-1.0);
        }
        double ticketPrice = 0.0;
        if (age < 12)
        {
            ticketPrice = ticketPrice + 5.00;
        }
        else if (age >= 65)
        {
            ticketPrice = ticketPrice + 6.00;
        }
        else
        {
            if (richiesta.IsStudent)
            {
                ticketPrice = ticketPrice + 7.50;
            }
            else 
            {
                ticketPrice = ticketPrice + 10.00;
            }
        }
        if (richiesta.IsWeekend)
        {
            ticketPrice = ticketPrice + 1.50;
        }
        ticketPrices.Add(ticketPrice);
    }
    return ticketPrices;
}    
#endif
