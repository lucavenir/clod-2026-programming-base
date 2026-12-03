#:sdk MSTest.Sdk@4.5.2

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static ConsegnaStudente;

// 13 — MANIAS LUCA — Traccia A — Esercizio 3
// Adattamento: classe contenitore e modificatori public static.
// Fonte: exams/consegne/a/Manias_Luca_Exam_3.cs
public static class ConsegnaStudente
{
    public static Dictionary<string, int> CalculateGuildScores(List<(string Player, string Guild, int Points, bool IsDisqualified)> matches)
    {
        Dictionary<string, int> result = new Dictionary<string, int> ();
        foreach ((string, int) aggregazione in matches)
        {
            if (matches.IsDisqualified || matches.Points < 0)
            {
                result = result;
            }
            else
            {
                result = result.Count;
            }
            string gilda = aggregazione.Item1;
            int punteggio = aggregazione.Item1;
        }
        if (Points < 0)
        {
                
        }
    }
}

[TestClass]
public class Esercizio3Tests
{
    [TestMethod]
    public void GuildScores_MatchExample()
    {
        var result = CalculateGuildScores([("Anna", "Lupi", 10, false), ("Marco", "Lupi", 5, true), ("Luca", "Corvi", -3, false),
             ("Sara", "Lupi", 8, false), ("Paolo", "Orsi", 12, false)]);

        Assert.AreEqual(2, result.Count);
        Assert.AreEqual(18, result["Lupi"]);
        Assert.AreEqual(12, result["Orsi"]);
    }

    [TestMethod]
    public void GuildScores_IncludeGuildWithOnlyZeroPoints()
    {
        var result = CalculateGuildScores([("Anna", "Corvi", 0, false), ("Luca", "Corvi", -2, false)]);

        Assert.AreEqual(1, result.Count);
        Assert.AreEqual(0, result["Corvi"]);
    }

    [TestMethod]
    public void GuildScores_SumEveryValidMatchIncludingRepeatPlayers()
    {
        var result = CalculateGuildScores([("Anna", "Lupi", 4, false), ("Paolo", "Orsi", 6, false), ("Anna", "Lupi", 4, false),
             ("Anna", "Lupi", 9, true), ("Sara", "Lupi", -3, false), ("Paolo", "Orsi", 3, false)]);

        Assert.AreEqual(2, result.Count);
        Assert.AreEqual(8, result["Lupi"]);
        Assert.AreEqual(9, result["Orsi"]);
    }

    [TestMethod]
    public void GuildScores_OmitGuildsWithoutValidMatches()
    {
        Assert.AreEqual(0, CalculateGuildScores([("Anna", "Lupi", 4, true), ("Paolo", "Orsi", -1, false)]).Count);
    }

    [TestMethod]
    public void GuildScores_ReturnEmptyForNoMatches()
    {
        Assert.AreEqual(0, CalculateGuildScores([]).Count);
    }
}

#if false // Sorgente originale integrale, escluso dalla compilazione dei test.
// Fonte: exams/consegne/a/Manias_Luca_Exam_3.cs
/*
Esercizio 3 (35 Punti) — Torneo di Giochi da Tavolo

Data una lista di risultati di partite, 
calcola e restituisce un dizionario che associa a ciascuna gilda (Guild) 
il punteggio totale accumulato dai suoi giocatori.
I risultati con IsDisqualified == true devono essere ignorati.
I risultati con Points < 0 devono essere ignorati.
Le gilde che non hanno alcun risultato valido non devono comparire nel dizionario restituito.

Esempio:
Input:  
[("Anna", "Lupi", 10, false), 
("Marco", "Lupi", 5, true), 
("Luca", "Corvi", -3, false), 
("Sara", "Lupi", 8, false), 
("Paolo", "Orsi", 12, false)]

Output: 
{ "Lupi": 18, "Orsi": 12 }
*/

Dictionary<string, int> CalculateGuildScores(List<(string Player, string Guild, int Points, bool IsDisqualified)> matches)
{
    Dictionary<string, int> result = new Dictionary<string, int> ();
    foreach ((string, int) aggregazione in matches)
    {
        if (matches.IsDisqualified || matches.Points < 0)
        {
            result = result;
        }
        else
        {
            result = result.Count;
        }
        string gilda = aggregazione.Item1;
        int punteggio = aggregazione.Item1;
    }
    if (Points < 0)
    {
            
    }
}
#endif
