#:sdk MSTest.Sdk@4.5.2

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static ConsegnaStudente;

// 02 — BON DANIEL — Traccia B — Esercizio 3
// Adattamento: classe contenitore e modificatori public static.
// Fonte: exams/consegne/b/Bon_Daniel_exam_3.cs
// Intervento (−2) — Tolti gli spazi ai bordi del genere prima di raggruppare.
// Intervento (−2) — Composto il titolo con la disponibilità senza la punteggiatura della tupla.
public static class ConsegnaStudente
{
    public static Dictionary<string, List<string>> GroupAvailableVinylsByGenre(List<(string Title, string Genre, int Stock)> catalog)
    {
        var output = catalog
        .Where(x=>x.Stock>0)
        .Select(x=>new{
            Title = x.Title.Trim(),
            Genere = x.Genre.Trim().ToUpper(),
            Copies = x.Stock==1? "[ULTIMA COPIA]": "("+x.Stock.ToString()+" copie)"
        })
        .GroupBy(x=>x.Genere)
        .ToDictionary(x=>x.Key,x=>x.Select(x=>$"{x.Title} {x.Copies}").ToList())
        ;


        return output;
    }
}

[TestClass]
public class Esercizio3Tests
{
    [TestMethod]
    public void AvailableVinyls_MatchExample()
    {
        var result = GroupAvailableVinylsByGenre([("  Kind of Blue ", "jazz", 3), ("Abbey Road", "Rock", 0),
            ("Dark Side", " rock ", 2), ("A Love Supreme", "JAZZ", 1)]);

        Assert.AreEqual(2, result.Count);
        CollectionAssert.AreEqual(new[] { "Kind of Blue (3 copie)", "A Love Supreme [ULTIMA COPIA]" }, result["JAZZ"]);
        CollectionAssert.AreEqual(new[] { "Dark Side (2 copie)" }, result["ROCK"]);
    }

    [TestMethod]
    public void AvailableVinyls_PreserveOrderAndDuplicatesWithinNormalizedGenre()
    {
        var result = GroupAvailableVinylsByGenre([("  Zeta ", " soft rock ", 2), ("Out", "Pop", -1),
            (" Alpha  Beta ", "Soft Rock", 1), ("Zeta", "SOFT ROCK", 2), ("Rest", "Pop", 0)]);

        Assert.AreEqual(1, result.Count);
        CollectionAssert.AreEqual(new[] { "Zeta (2 copie)", "Alpha  Beta [ULTIMA COPIA]", "Zeta (2 copie)" },
            result["SOFT ROCK"]);
    }

    [TestMethod]
    public void AvailableVinyls_OmitGenresWithOnlyNonPositiveStock()
    {
        Assert.AreEqual(0, GroupAvailableVinylsByGenre([("A", "Pop", 0), ("B", "Jazz", -2)]).Count);
    }

    [TestMethod]
    public void AvailableVinyls_ReturnEmptyForEmptyCatalog()
    {
        Assert.AreEqual(0, GroupAvailableVinylsByGenre([]).Count);
    }
}

#if false // Sorgente originale integrale, escluso dalla compilazione dei test.
// Fonte: exams/consegne/b/Bon_Daniel_exam_3.cs
List<(string Title, string Genre, int Stock)> Input = [("  Kind of Blue ", "jazz", 3), ("Abbey Road", "Rock", 0), ("Dark Side", " rock ", 2), ("A Love Supreme", "JAZZ", 1)];

foreach(var element in GroupAvailableVinylsByGenre(Input))
    Console.WriteLine(element.Key+": ["+string.Join(" ", element.Value)+"]");

Dictionary<string, List<string>> GroupAvailableVinylsByGenre(List<(string Title, string Genre, int Stock)> catalog)
{
    var output = catalog
    .Where(x=>x.Stock>0)
    .Select(x=>new{
        Title = x.Title.Trim(),
        Genere = x.Genre.ToUpper(),
        Copies = x.Stock==1? "[ULTIMA COPIA]": "("+x.Stock.ToString()+" copie)"
    })
    .GroupBy(x=>x.Genere)
    .ToDictionary(x=>x.Key,x=>x.Select(x=>(x.Title, x.Copies).ToString()).ToList())
    ;


    return output;
}
#endif
