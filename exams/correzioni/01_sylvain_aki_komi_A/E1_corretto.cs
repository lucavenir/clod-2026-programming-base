#:sdk MSTest.Sdk@4.5.2

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static ConsegnaStudente;

// 01 — AKI KOMI SYLVAIN — Traccia A — Esercizio 1
// Adattamento: classe contenitore e modificatori public static.
// Fonte: exams/consegne/a/Ayi_SylvainKomi_exam_1.cs
// Intervento (−2) — Il prezzo è calcolato solo nel ramo per le età valide.
public static class ConsegnaStudente
{
    public static List<double> CalculateCinemaTicketPrices(List<(int Age, bool IsStudent, bool IsWeekend)> requests)
    {
        
        List<Double> Prices = [];
        for (int i = 0; i < requests.Count; i++)
        {
          var TheRequest = requests[i];

          if (TheRequest.Age < 0)
          {
             Prices.Add(-1.0);
             
          }
          else
          {

              double price = 0;

                if(TheRequest.Age < 12)
                {
                    price = 5.00;
                }
                else if (TheRequest.Age >=65)
                {
                    price = 6.00 ;
                }
                 else
                {
                    if (TheRequest.IsStudent)
                    {
                        price = 7.50;
                    }
                    else
                    {
                        price = 10.00;
                    }
                }
                 if (TheRequest.IsWeekend)
                {
                    price += 1.50;
                }

                Prices.Add(price);
          }
        }
         return Prices;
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
// Fonte: exams/consegne/a/Ayi_SylvainKomi_exam_1.cs
﻿
List<(int Age, bool IsStudent, bool IsWeekend)> richieste = 
[
    (10, false, false), 
    (22, true, true), 
    (70, false, true),
    (-3, false, false)
];

List<double> prezziFinali = CalculateCinemaTicketPrices(richieste);
Console.WriteLine(string.Join(", ", prezziFinali)); 

List<double> CalculateCinemaTicketPrices(List<(int Age, bool IsStudent, bool IsWeekend)> requests)
{
    
    List<Double> Prices = [];
    for (int i = 0; i < requests.Count; i++)
    {
      var TheRequest = requests[i];

      if (TheRequest.Age < 0)
      {
         Prices.Add(-1.0);
         
      }
       
      double price = 0;

        if(TheRequest.Age < 12)
        {
            price = 5.00;
        }
        else if (TheRequest.Age >=65)
        {
            price = 6.00 ;
        }
         else
        {
            if (TheRequest.IsStudent)
            {
                price = 7.50;
            }
            else
            {
                price = 10.00;
            }
        }
         if (TheRequest.IsWeekend)
        {
            price += 1.50;
        }

        Prices.Add(price);
    }
     return Prices;
}


    

    



// //Se Age < 0 → il prezzo è -1.0 (richiesta non valida).
// Se Age < 12 → prezzo base 5.00€.
// Se Age >= 65 → prezzo base 6.00€.
// In tutti gli altri casi (12 <= Age < 65): prezzo base 7.50€ se IsStudent == true, altrimenti 10.00€.
// Se la richiesta è valida (Age >= 0) e IsWeekend == true, si aggiunge un supplemento fisso di 1.50€ al prezzo base.
// Esempio:
#endif
