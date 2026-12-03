#:sdk MSTest.Sdk@4.5.2

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static ConsegnaStudente;

// 12 — LACCHIN FILIPPO — Traccia F — Esercizio 3
// Adattamento: classe contenitore e modificatori public static.
// Fonte: exams/consegne/f/lacchin_filippo_exam_3.cs
public static class ConsegnaStudente
{
    public static Dictionary<string, double> FindLowStockBooks(
        Dictionary<string, (int CurrentCopies, int MaxCopies)> inventory)
    {

        return inventory
        .Where(x =>
        {
            var (CurrentCopies, MaxCopies) = x.Value;
            var(100.0*currentCopies)/MaxCopies;
            return x < .25;
        })
        .GroupBy(g => g.Title)
        .ToDictionary(
            K => K.Key,
            K => Select(x => x.Value).ToList()
        );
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
// Fonte: exams/consegne/f/lacchin_filippo_exam_3.cs

using System.ComponentModel.Design;
using System.IO.Pipelines;
using System.Security.Cryptography.X509Certificates;

Dictionary<string, (int CurrentCopies, int MaxCopies)> prova1 = { "Il Nome della Rosa", (4, 20), "Dune", (15, 20), "1984", (5, 20), "Guida Galattica", (0, 10)};

Dictionary<string, double> result = FindLowStockBooks(prova1);
foreach(var coppia in result)
{
 Console.WriteLine($"{coppia.Key} = {coppia.Value}");
}
Dictionary<string, double> FindLowStockBooks(
    Dictionary<string, (int CurrentCopies, int MaxCopies)> inventory)
{

    return inventory
    .Where(x =>
    {
        var (CurrentCopies, MaxCopies) = x.Value;
        var(100.0*currentCopies)/MaxCopies;
        return x < .25;
    })
    .GroupBy(g => g.Title)
    .ToDictionary(
        K => K.Key,
        K => Select(x => x.Value).ToList()
    );
}
#endif
