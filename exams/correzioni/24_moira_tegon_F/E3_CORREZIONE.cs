#:sdk MSTest.Sdk@4.5.2

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static ConsegnaStudente;

// 24 — TEGON MOIRA — Traccia F — Esercizio 3
// Adattamento: classe contenitore e modificatori public static.
// Fonte: exams/consegne/f/tegon_moira_exam_3.cs
public static class ConsegnaStudente
{
    public static Dictionary<string, double> FindLowStockBooks(Dictionary<string, (int CurrentCopies, int MaxCopies)> inventory)
    {
        Dictionary<string, double> result = [];
        foreach(var (Key,Value) in inventory)
        {
            if(Value.CurrentCopies <= (Value.MaxCopies * 0.25) && Value.MaxCopies > 0)
            {
                if(!result.ContainsKey(Key)) result[Key] = 0.0;
                // Ricordati che mi ignora il .0, ma è davvero un double :) <3
                result[Key] = (100.0 * Value.CurrentCopies) / Value.MaxCopies;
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
// Fonte: exams/consegne/f/tegon_moira_exam_3.cs
/*** ASSUNZIONI
 - il dizionario di input contiene stringhe sempre valide per le chiavi (non nulle, da non normalizzare, non vuote)
 - le copie attuali sono sempre un numero >= 0
*/

/*** SCELTA IMPLEMENTATIVA
 - so che in C# è idiomatico TryGetValue per accedere ai dizionari, ma ho preferito utilizzare ContainsKey
   perché il valore della chiave andrebbe comunque a sovrascriversi se il dizionario di input contenesse doppioni.
   Se la chiave avesse avuto per valore una collezione, ad esempio una lista, allora avrei utilizzato
   TryGetValue per aggiungere il nuovo valore alla collezione.
*/


// TEST
Dictionary<string, (int CurrentCopies, int MaxCopies)> inventory = [];
inventory["Il Nome della Rosa"] = (4, 21);
inventory["Dune"] = (15, 20);
inventory["1984"] = (5, 20);
inventory["Guida Galattica"] = (0, 10);
inventory["Dark Knight"] = (2,3);        // copie attuali <= 25%
inventory["Ocean's 11"] = (2,0);         // max copie < 1

// non-empty dictionary: OK
Dictionary<string, double> test = FindLowStockBooks(inventory);
foreach(var (Key,Value) in test) Console.WriteLine($"{Key} : {Value}");


// IMPLEMENTATION
Dictionary<string, double> FindLowStockBooks(Dictionary<string, (int CurrentCopies, int MaxCopies)> inventory)
{
    Dictionary<string, double> result = [];
    foreach(var (Key,Value) in inventory)
    {
        if(Value.CurrentCopies <= (Value.MaxCopies * 0.25) && Value.MaxCopies > 0)
        {
            if(!result.ContainsKey(Key)) result[Key] = 0.0;
            // Ricordati che mi ignora il .0, ma è davvero un double :) <3
            result[Key] = (100.0 * Value.CurrentCopies) / Value.MaxCopies;
        }
    }
    
    return result;
}
#endif
