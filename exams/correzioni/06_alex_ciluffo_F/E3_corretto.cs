#:sdk MSTest.Sdk@4.5.2

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static ConsegnaStudente;

// 06 — CILUFFO ALEX — Traccia F — Esercizio 3
// Adattamento: classe contenitore e modificatori public static.
// Fonte: exams/consegne/f/cilluffo_alex_exam_3.cs
// Intervento (−3) — Usati chiave e valore della stessa voce dell’inventario, conservando confronto e formula della consegna.
// Intervento (−2) — Escluse anche le capienze pari a zero prima della divisione.
public static class ConsegnaStudente
{
    public static Dictionary<string, double> FindLowStockBooks(Dictionary<string, (int CurrentCopies, int MaxCopies)> inventory)
    {
        var result = new Dictionary<string, double>();
        foreach (var libro in inventory)
        {
            if (libro.Value.MaxCopies > 0)
            {
                var comparare = 0.25 * libro.Value.MaxCopies;
                var percentuale = 100.0 * libro.Value.CurrentCopies / libro.Value.MaxCopies;
                if (comparare >= libro.Value.CurrentCopies)
                {
                    result[libro.Key] = percentuale;
                }
            }
        }

        return result;
    }
}

[TestClass]
public class Esercizio3Tests
{
    [TestMethod]
    public void LowStockBooks_MatchExample()
    {
        var result = FindLowStockBooks(new()
            {
                ["Il Nome della Rosa"] = (4, 20), ["Dune"] = (15, 20),
                ["1984"] = (5, 20), ["Guida Galattica"] = (0, 10)
            });

        Assert.AreEqual(3, result.Count);
        Assert.AreEqual(20.0, result["Il Nome della Rosa"], 0.000001);
        Assert.AreEqual(25.0, result["1984"], 0.000001);
        Assert.AreEqual(0.0, result["Guida Galattica"], 0.000001);
    }

    [TestMethod]
    public void LowStockBooks_UseFractionalPercentageWithoutRoundingThreshold()
    {
        var result = FindLowStockBooks(new()
            {
                ["Nearly low"] = (25, 99), ["Below threshold"] = (1, 7), ["At threshold"] = (1, 4)
            });

        Assert.AreEqual(2, result.Count);
        Assert.AreEqual(100.0 / 7, result["Below threshold"], 0.000001);
        Assert.AreEqual(25.0, result["At threshold"], 0.000001);
    }

    [TestMethod]
    public void LowStockBooks_SkipZeroAndNegativeCapacity()
    {
        var result = FindLowStockBooks(new() { ["A"] = (0, 0), ["B"] = (1, -4), ["C"] = (2, 10) });

        Assert.AreEqual(1, result.Count);
        Assert.AreEqual(20.0, result["C"], 0.000001);
    }

    [TestMethod]
    public void LowStockBooks_ReturnEmptyWhenAllBooksAreAboveThreshold()
    {
        Assert.AreEqual(0, FindLowStockBooks(new() { ["A"] = (2, 7), ["B"] = (5, 5) }).Count);
    }

    [TestMethod]
    public void LowStockBooks_ReturnEmptyForEmptyInventory()
    {
        Assert.AreEqual(0, FindLowStockBooks(new()).Count);
    }
}

#if false // Sorgente originale integrale, escluso dalla compilazione dei test.
// Fonte: exams/consegne/f/cilluffo_alex_exam_3.cs


Dictionary<string, double> FindLowStockBooks(Dictionary<string, (int CurrentCopies, int MaxCopies)> inventory){


var result = new Dictionary <string , double> ();

foreach (string item in Dictionary){

foreach (var libro in inventory)
    {

    if(inventory.MaxCopies >= 0)
        {
    
        
    var comparare = 0.25*libro.MaxCopies;

    var percentuale = 100.0*libro.CurrentCopies/libro.MaxCopies;

        if( comparare >= libro.CurrentCopies)
        {
            
            result[item] = percentuale;
            
            

        }


}

    }

}

return result;

}
#endif
