#:sdk MSTest.Sdk@4.5.2

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static ConsegnaStudente;

// 09 — FRANZONI GABRIELE — Traccia C — Esercizio 1
// Adattamento: classe contenitore e modificatori public static.
// Fonte: exams/consegne/c/Franzoni_Gabriele_exam_1.cs
// Intervento (−2) — La tariffa e il supplemento sono calcolati solo per gli ordini validi.
public static class ConsegnaStudente
{
    public static List<double> CalculateBakeryShippingCosts(List<(int OrderAmount, int DistanceKm, bool IsExpress)> orders)
    {
        double minDistance = 3.00;
        double midDistance = 6.00;
        double maxDistance = 10.00;


        double delivery = 4.00;
        double error = -1.0;

        List<double> result = [];

        foreach (var (OrderAmount, DistanceKm, IsExpress) in orders)
        {
            if (OrderAmount < 0 || DistanceKm < 0)
            {
                result.Add(error);
                
            }
            else
            {

                double total = 0.0;

                if (OrderAmount < 50)
                {
                    if (DistanceKm <= 5)
                        total += minDistance;



                    else if (DistanceKm <= 15)
                        total += midDistance;


                            else
                        total += maxDistance;
                }

                if (IsExpress)
                {
                    total += delivery;
                }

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
    public void BakeryShipping_MatchesExample()
    {
        var result = CalculateBakeryShippingCosts([(60, 10, false), (30, 4, false), (25, 12, true), (55, 20, true), (-5, 3, false)]);
        CollectionAssert.AreEqual(new double[] { 0.0, 3.0, 10.0, 4.0, -1.0 }, result);
    }

    [TestMethod]
    public void BakeryShipping_UsesInclusiveDistanceBoundaries()
    {
        var result = CalculateBakeryShippingCosts([(0, 0, false), (49, 5, false), (49, 6, false), (49, 15, false), (49, 16, false)]);
        CollectionAssert.AreEqual(new double[] { 3.0, 3.0, 6.0, 6.0, 10.0 }, result);
    }

    [TestMethod]
    public void BakeryShipping_MakesBaseCostFreeStartingAtFiftyEuros()
    {
        var result = CalculateBakeryShippingCosts([(49, 16, true), (50, 16, true), (50, 16, false), (49, 5, true)]);
        CollectionAssert.AreEqual(new double[] { 14.0, 4.0, 0.0, 7.0 }, result);
    }

    [TestMethod]
    public void BakeryShipping_RejectsEitherNegativeFieldBeforeApplyingOtherRules()
    {
        var result = CalculateBakeryShippingCosts([(-1, 5, true), (50, -1, true), (-1, -1, false)]);
        CollectionAssert.AreEqual(new double[] { -1.0, -1.0, -1.0 }, result);
    }

    [TestMethod]
    public void BakeryShipping_ReturnsEmptyForNoOrders()
    {
        Assert.AreEqual(0, CalculateBakeryShippingCosts([]).Count);
    }

}

#if false // Sorgente originale integrale, escluso dalla compilazione dei test.
// Fonte: exams/consegne/c/Franzoni_Gabriele_exam_1.cs
List<(int OrderAmount, int DistanceKm, bool IsExpress)> Input = [(60, 10, false), (30, 4, false), (25, 12, true), (55, 20, true), (-5, 3, false)];

// output[0.0, 3.0, 10.0, 4.0, -1.0]


System.Console.WriteLine(string.Join(" | ", CalculateBakeryShippingCosts(Input)));





List<double> CalculateBakeryShippingCosts(List<(int OrderAmount, int DistanceKm, bool IsExpress)> orders)
{
    double minDistance = 3.00;
    double midDistance = 6.00;
    double maxDistance = 10.00;


    double delivery = 4.00;
    double error = -1.0;

    List<double> result = [];

    foreach (var (OrderAmount, DistanceKm, IsExpress) in orders)
    {
        if (OrderAmount < 0 || DistanceKm < 0)
        {
            result.Add(error);
            
        }

        double total = 0.0;

        if (OrderAmount < 50)
        {
            if (DistanceKm <= 5)
                total += minDistance;



            else if (DistanceKm <= 15)
                total += midDistance;


                    else
                total += maxDistance;
        }

        if (IsExpress)
        {
            total += delivery;
        }

        result.Add(total);
    }

    return result;
}
#endif
