#:sdk MSTest.Sdk@4.5.2

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static ConsegnaStudente;

// 19 — PARO GIOVANNI — Traccia A — Esercizio 3
// Adattamento: classe contenitore e modificatori public static.
// Fonte: exams/consegne/a/paro_giovanni_exam_3.cs
// Intervento (−2) — Esclusi gli squalificati dal ramo che aggiorna i punteggi.
// Intervento (−3) — Inizializzato o accumulato il punteggio per ogni gilda valida.
public static class ConsegnaStudente
{
    public static Dictionary<string, int> CalculateGuildScores(List<(string Player, string Guild, int Points, bool IsDisqualified)> matches)
    {
        Dictionary<string, int> result =[];
        foreach (var (Player, Guild, Points, IsDisqualified) in matches)
        {
            if (!IsDisqualified && Points >= 0)                   //per raggruppare tutti i cognomi uguale dovrei fare un cointainsKey() ma non me lo da
            {
                if (result.ContainsKey(Guild))
                    result[Guild] += Points;
                else
                    result[Guild] = Points;
            }
        }
        return result;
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
// Fonte: exams/consegne/a/paro_giovanni_exam_3.cs
List<(string Player, string Guild, int Points, bool IsDisqualified)> matches=[("Anna", "Lupi", 10, false), ("Marco", "Lupi", 5, true), ("Luca", "Corvi", -3, false), ("Sara", "Lupi", 8, false), ("Paolo", "Orsi", 12, false)];

Dictionary<string,int> result = CalculateGuildScores(matches);
Console.WriteLine(string.Join("\n", result));

Dictionary<string, int> CalculateGuildScores(List<(string Player, string Guild, int Points, bool IsDisqualified)> matches)
{
    Dictionary<string, int> result =[];
    foreach (var (Player, Guild, Points, IsDisqualified) in matches)
    {
        if (!IsDisqualified && Points >= 0)                   //per raggruppare tutti i cognomi uguale dovrei fare un cointainsKey() ma non me lo da
        {
            result[Guild]=Points;
        }
        else if (Points < 0)
        {
            
        }
        else
        {
            result[Guild]+=Points;
        }
    }
    return result;
}
#endif
