#:sdk MSTest.Sdk@4.5.2

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static ConsegnaStudente;

// 15 — MEHNI NOUFAL — Traccia C — Esercizio 1
// Adattamento: classe contenitore e modificatori public static.
// Fonte: exams/consegne/c/mehni_noufal_exam_1.cs
// Intervento (−2) — Gli ordini invalidi sono gestiti prima delle altre tariffe.
public static class ConsegnaStudente
{
    public static List<double> CalculateBakeryShippingCosts(List<(int OrderAmount,int DistanceKm,bool IsExpress)> orders)
    {
        List<double> result=[];
        
        foreach(var (OrderAmount,DistanceKm,IsExpress) in orders)
        {
            if (OrderAmount < 0 || DistanceKm < 0)
            {
                result.Add(-1.0);
            }
            else
            {
                 if(OrderAmount>=50)
                {
                    result.Add(0.0);
                }
                if(DistanceKm <= 5 )
                {
                    result.Add(3.00);
                }
                if(DistanceKm<=15 && DistanceKm>5)
                {
                    result.Add(6.0);
                }
                if(DistanceKm>15)
                {
                    result.Add(10.0);
                }
                if(IsExpress==true)
                {
                    result.Add(4.0);
                }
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
// Fonte: exams/consegne/c/mehni_noufal_exam_1.cs

List<double> result = CalculateBakeryShippingCosts([(60, 10, false), (30, 4, false), (25, 12, true), (55, 20, true), (-5, 3, false)]);
Console.WriteLine(string.Join(",",result));

List<double> CalculateBakeryShippingCosts(List<(int OrderAmount,int DistanceKm,bool IsExpress)> orders)
{
    List<double> result=[];
    
    foreach(var (OrderAmount,DistanceKm,IsExpress) in orders)
    {
         if(OrderAmount>=50)
        {
            result.Add(0.0);
        }
        if(DistanceKm <= 5 )
        {
            result.Add(3.00);
        }
        if(DistanceKm<=15 && DistanceKm>5)
        {
            result.Add(6.0);
        }
        if(DistanceKm>15)
        {
            result.Add(10.0);
        }
        if(IsExpress==true)
        {
            result.Add(4.0);
        }
        else
        {
            
        
         if(OrderAmount<0 || DistanceKm<0)
            {
                result.Add(-1.0);
            }
        }
        
        
    }
    return result;
}



#endif
