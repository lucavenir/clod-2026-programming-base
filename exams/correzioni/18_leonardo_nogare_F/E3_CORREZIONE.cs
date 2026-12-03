#:sdk MSTest.Sdk@4.5.2

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static ConsegnaStudente;

// 18 — NOGARÈ LEONARDO — Traccia F — Esercizio 3
// Adattamento: classe contenitore e modificatori public static.
// Fonte: exams/consegne/f/nogarè_leonardo_exam_3.cs
public static class ConsegnaStudente
{
    public static Dictionary<string, double> FindLowStockBooks(Dictionary<string, (int CurrentCopies, int MaxCopies)> inventory)
    {
        Dictionary<string, double> LowStockBooks = new();                                           //inizializzo dizionario di ritorno
        foreach(KeyValuePair <string, (int CurrentCopies, int MaxCopies)> book in inventory)        //per ogni libro presente nell'inventario
        {
            string Title = book.Key;                                                                //per rendere il codice più leggibile creo variabile Title
            int MaxCopies = book.Value.MaxCopies;                                                   //MaxCopies
            int CurrentCopies = book.Value.CurrentCopies;                                           //e CurrentCopies e ci carico dentro i valori relativi al libro corrente
            if ( MaxCopies > 0 && CurrentCopies <= MaxCopies * 0.25)                                //se MaxCopies è positivo e se CurrentCopies è minore o uguale al 25% di MaxCopies
            {
                double ResidualPercentage = 100.0 * CurrentCopies / MaxCopies;                      //calcolo la percentuale residua
                LowStockBooks [Title] = ResidualPercentage;                                         //creo la chiave Title in dizionario di ritorno con valore ResidualPercentage
                /*
                prima di aggiungere il libro al dizionario non ho verificato che la chiave non sia presente poichè ciclando su un dizionario è impossibile 
                che si presentino due chiavi identiche (vincolo di dominio dei dizionari, le chiavi sono univoche).
                */
            }
        }

        return LowStockBooks;                                                                       //ritorno al chiamante il dizionario.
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
// Fonte: exams/consegne/f/nogarè_leonardo_exam_3.cs
/*
Esercizio 3 (35 Punti) — Allerta Scorte Libreria

Scrivi la funzione:

Dictionary<string, double> FindLowStockBooks(Dictionary<string, (int CurrentCopies, int MaxCopies)> inventory)

La funzione riceve un dizionario che associa a ciascun titolo di libro le sue copie attuali e la capienza massima a scaffale 
(CurrentCopies, MaxCopies). 

Deve restituire un nuovo dizionario Dictionary<string, double> che:

    Contiene solo i libri la cui giacenza attuale è minore o uguale al 25% di MaxCopies;
    Associa a ciascun libro selezionato la sua percentuale di scorta residua (es. 20.0 per il 20%);
    Ignora eventuali voci con MaxCopies <= 0.

Esempio:
Input:  { "Il Nome della Rosa": (4, 20), "Dune": (15, 20), "1984": (5, 20), "Guida Galattica": (0, 10) }

Output: { "Il Nome della Rosa": 20.0, "1984": 25.0, "Guida Galattica": 0.0 }
*/

/*
PROVA DI INPUT/OUTPUT
Dictionary<string, (int, int)> input = new()
{
    {"Il Nome della Rosa", (4, 20)},
    {"Dune", (15, 20)},
    {"1984", (5, 20)},
    {"Guida Galattica", (0, 10)}
};
Console.WriteLine(String.Join("\n", FindLowStockBooks(input)));
*/

Dictionary<string, double> FindLowStockBooks(Dictionary<string, (int CurrentCopies, int MaxCopies)> inventory)
{
    Dictionary<string, double> LowStockBooks = new();                                           //inizializzo dizionario di ritorno
    foreach(KeyValuePair <string, (int CurrentCopies, int MaxCopies)> book in inventory)        //per ogni libro presente nell'inventario
    {
        string Title = book.Key;                                                                //per rendere il codice più leggibile creo variabile Title
        int MaxCopies = book.Value.MaxCopies;                                                   //MaxCopies
        int CurrentCopies = book.Value.CurrentCopies;                                           //e CurrentCopies e ci carico dentro i valori relativi al libro corrente
        if ( MaxCopies > 0 && CurrentCopies <= MaxCopies * 0.25)                                //se MaxCopies è positivo e se CurrentCopies è minore o uguale al 25% di MaxCopies
        {
            double ResidualPercentage = 100.0 * CurrentCopies / MaxCopies;                      //calcolo la percentuale residua
            LowStockBooks [Title] = ResidualPercentage;                                         //creo la chiave Title in dizionario di ritorno con valore ResidualPercentage
            /*
            prima di aggiungere il libro al dizionario non ho verificato che la chiave non sia presente poichè ciclando su un dizionario è impossibile 
            che si presentino due chiavi identiche (vincolo di dominio dei dizionari, le chiavi sono univoche).
            */
        }
    }

    return LowStockBooks;                                                                       //ritorno al chiamante il dizionario.
}
#endif
