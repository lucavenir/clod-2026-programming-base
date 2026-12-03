#:sdk MSTest.Sdk@4.5.2

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static ConsegnaStudente;

// 23 — SPINA MATTEO — Traccia E — Esercizio 2
// Adattamento: classe contenitore e modificatori public static.
// Codice della consegna e test della traccia E.
// Fonte: exams/consegne/e/spina_matteo_exam_2.cs
public static class ConsegnaStudente
{
    public static Dictionary<int, int> ComputeMinimalChange(int amountCents)
    {
        if (amountCents <= 0) return new Dictionary<int, int> { };

        List<int> coinsValues = [200, 100, 50, 20, 10, 5, 2, 1];
        Dictionary<int, int> result = new();

        coinsValues.Aggregate(amountCents, (remainingCents, coinValue) =>
        {
            int numberOfCoins = remainingCents / coinValue;
            if (numberOfCoins > 0) { result.TryAdd(coinValue, numberOfCoins); }
            return remainingCents % coinValue;
        });

        return result;
    }
}

[TestClass]
public class Esercizio2Tests
{
    [TestMethod]
    public void MinimalChange_MatchesExample()
    {
        var result = ComputeMinimalChange(287);

        Assert.AreEqual(6, result.Count);
        Assert.AreEqual(1, result[200]);
        Assert.AreEqual(1, result[50]);
        Assert.AreEqual(1, result[20]);
        Assert.AreEqual(1, result[10]);
        Assert.AreEqual(1, result[5]);
        Assert.AreEqual(1, result[2]);
    }

    [TestMethod]
    public void MinimalChange_UsesOnlyTheNeededDenominationForExactMultiple()
    {
        var result = ComputeMinimalChange(600);

        Assert.AreEqual(1, result.Count);
        Assert.AreEqual(3, result[200]);
    }

    [TestMethod]
    public void MinimalChange_UsesOneCentForOddRemainder()
    {
        var result = ComputeMinimalChange(3);

        Assert.AreEqual(2, result.Count);
        Assert.AreEqual(1, result[2]);
        Assert.AreEqual(1, result[1]);
    }

    [TestMethod]
    public void MinimalChange_UsesOneHundredAndMultipleSmallerCoins()
    {
        var result = ComputeMinimalChange(199);

        Assert.AreEqual(5, result.Count);
        Assert.AreEqual(1, result[100]);
        Assert.AreEqual(1, result[50]);
        Assert.AreEqual(2, result[20]);
        Assert.AreEqual(1, result[5]);
        Assert.AreEqual(2, result[2]);
    }

    [TestMethod]
    public void MinimalChange_UsesOneCoinForExactDenomination()
    {
        var result = ComputeMinimalChange(50);

        Assert.AreEqual(1, result.Count);
        Assert.AreEqual(1, result[50]);
    }

    [TestMethod]
    public void MinimalChange_ReturnsEmptyForZero()
    {
        Assert.AreEqual(0, ComputeMinimalChange(0).Count);
    }

    [TestMethod]
    public void MinimalChange_ReturnsEmptyForNegativeAmount()
    {
        Assert.AreEqual(0, ComputeMinimalChange(-1).Count);
    }

}

#if false // Sorgente originale integrale, escluso dalla compilazione dei test.
// Fonte: exams/consegne/e/spina_matteo_exam_2.cs
// spina_matteo_exam_2.cs

// Dictionary<int, int> ComputeMinimalChange(int amountCents)

// Un distributore automatico di caffè deve erogare un resto pari ad amountCents
//  centesimi usando il minor numero possibile di monete. I tagli di monete 
// disponibili (in centesimi) sono: 200, 100, 50, 20, 10, 5, 2, 1 (in quantità illimitata).

// La funzione restituisce un dizionario dove la chiave è il taglio della moneta
//  e il valore è il numero di monete erogate di quel taglio.
// Nel dizionario devono comparire solo i tagli effettivamente utilizzati (quantità > 0).
// Se amountCents <= 0, restituisce un dizionario vuoto.


// Esempio:
// Input:  287
// Output: { 200: 1, 50: 1, 20: 1, 10: 1, 5: 1, 2: 1 }


Dictionary<int, int> ComputeMinimalChange(int amountCents)
{
    if (amountCents <= 0) return new Dictionary<int, int> { };

    List<int> coinsValues = [200, 100, 50, 20, 10, 5, 2, 1];
    Dictionary<int, int> result = new();

    coinsValues.Aggregate(amountCents, (remainingCents, coinValue) =>
    {
        int numberOfCoins = remainingCents / coinValue;
        if (numberOfCoins > 0) { result.TryAdd(coinValue, numberOfCoins); }
        return remainingCents % coinValue;
    });

    return result;
}

List<int> inputs = [287, 100, 0, 13];
var outputs = inputs.Select(input => ComputeMinimalChange(input)).ToList();
foreach (var output in outputs)
{
    Console.WriteLine("----");

    foreach (var (k, v) in output)
    {
        Console.WriteLine($"{k}: {v}");
    }
}
// output= { 200: 1, 50: 1, 20: 1, 10: 1, 5: 1, 2: 1 };
#endif
