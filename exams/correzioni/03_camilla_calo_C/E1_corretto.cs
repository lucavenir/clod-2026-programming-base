#:sdk MSTest.Sdk@4.5.2

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static ConsegnaStudente;

// 03 — CALÒ CAMILLA — Traccia C — Esercizio 1
// Adattamento: classe contenitore e modificatori public static.
// Fonte: exams/consegne/c/calo_camilla_exam_1.cs
// Intervento (−2) — La consegna standard è gratuita a partire da 50 € inclusi.
// Intervento (−3) — Aggiunto il supplemento express al costo di ogni ordine valido.
public static class ConsegnaStudente
{
    public static List<double> CalculateBakeryShippingCosts(List<(int OrderAmount, int DistanceKm, bool IsExpress)> orders)
    {
        List<double> result = [];
        foreach (var (OrderAmount, DistanceKm, IsExpress) in orders)
        {
            double supplemento = IsExpress ? 4.0 : 0.0;
            if (OrderAmount < 0 || DistanceKm < 0)
            {
                result.Add(- 1.00);
            }
            else if (OrderAmount >= 50)
            {
                result.Add(0.00 + supplemento);
            }
            else if (DistanceKm <= 5)
            {
                result.Add(3.00 + supplemento);
            }
            else if (DistanceKm > 5 && DistanceKm <= 15)
            {
                result.Add(6.00 + supplemento);
            }
            else if (DistanceKm > 15)
            {
                result.Add(10.00 + supplemento);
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
// Fonte: exams/consegne/c/calo_camilla_exam_1.cs
/*La funzione riceve una lista di ordini di una pasticceria e restituisce una nuova lista con il costo di consegna in Euro per ciascun ordine, 
nello stesso ordine, secondo queste regole:
Se OrderAmount < 0 oppure DistanceKm < 0 → il costo è -1.0 (ordine non valido).
Se OrderAmount >= 50 → costo base 0.00€ (consegna standard gratuita).
Altrimenti, il costo base dipende dalla distanza:
DistanceKm <= 5 → 3.00€.
DistanceKm <= 15 (e > 5) → 6.00€.
DistanceKm > 15 → 10.00€.
Se l'ordine è valido e IsExpress == true, si aggiunge un supplemento fisso di 4.00€ (anche quando il costo base è gratuito).
Esempio:
Input:  [(60, 10, false), (30, 4, false), (25, 12, true), (55, 20, true), (-5, 3, false)]
Output: [0.0, 3.0, 10.0, 4.0, -1.0]
*/

List<(int, int, bool)> orders = [(60, 10, false), (30, 4, false), (25, 12, true), (55, 20, true), (-5, 3, false)];

Console.WriteLine(String.Join("\n", CalculateBakeryShippingCosts(orders)));



List<double> CalculateBakeryShippingCosts(List<(int OrderAmount, int DistanceKm, bool IsExpress)> orders)
{
    List<double> result = [];
    foreach (var (OrderAmount, DistanceKm, IsExpress) in orders)
    {
        if (OrderAmount < 0 || DistanceKm < 0)
        {
            result.Add(- 1.00);
        }
        else if (OrderAmount > 50)
        {
            result.Add(0.00);
        }
        else if (DistanceKm <= 5)
        {
            result.Add(3.00);
        }
        else if (DistanceKm > 5 && DistanceKm <= 15)
        {
            result.Add(6.00);
        }
        else if (DistanceKm > 15)
        {
            result.Add(10.00);
        }
    }
    return result;
}

//non so come aggiungere +4 ad ogni elemento se IsExpress true :(
#endif
