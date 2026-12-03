#:sdk MSTest.Sdk@4.5.2

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static ConsegnaStudente;

// 18 — NOGARÈ LEONARDO — Traccia F — Esercizio 1
// Adattamento: classe contenitore e modificatori public static.
// Fonte: exams/consegne/f/nogarè_leonardo_exam_1.cs
// Intervento (−2) — Il controllo dei dati invalidi comprende l’umidità negativa.
public static class ConsegnaStudente
{
    public static List<string> ClassifyCheeseBatches(List<(int AgingMonths, double HumidityPercent, bool HasDefects)> batches)
    {
        return batches
            .Select(batch =>                                                                                                    //per ogni batch
            {
                if(batch.AgingMonths < 0 || batch.HumidityPercent < 0 || batch.HumidityPercent > 100) return "INVALID";                                      //verifico regola 1
                if(batch.HasDefects) return "REJECTED";                                                                         //verifico regola 2
                if(batch.AgingMonths >=24 && 75.0 <= batch.HumidityPercent && batch.HumidityPercent <= 85.0)  return "RISERVA"; //verifico regola 3
                if(batch.AgingMonths >= 12) return "STAGIONATO";                                                                //verifico regola 4
                return "FRESCO";                                                                                                //tutti gli altri casi
            })
            .ToList();                                                                                                          //converto in list.
    }
}

[TestClass]
public class Esercizio1Tests
{
    [TestMethod]
    public void CheeseBatches_MatchExample()
    {
        var result = ClassifyCheeseBatches([(30, 80.0, false), (18, 70.0, false), (6, 82.0, false), (28, 80.0, true), (-2, 80.0, false)]);
        CollectionAssert.AreEqual(new string[] { "RISERVA", "STAGIONATO", "FRESCO", "REJECTED", "INVALID" }, result);
    }

    [TestMethod]
    public void CheeseBatches_UseInclusiveAgingAndHumidityThresholds()
    {
        var result = ClassifyCheeseBatches([(11, 80.0, false), (12, 80.0, false), (23, 80.0, false), (24, 75.0, false),
             (24, 85.0, false), (24, 74.99, false), (24, 85.01, false)]);
        CollectionAssert.AreEqual(new string[] { "FRESCO", "STAGIONATO", "STAGIONATO", "RISERVA", "RISERVA", "STAGIONATO", "STAGIONATO" }, result);
    }

    [TestMethod]
    public void CheeseBatches_ValidateHumidityAtZeroAndOneHundred()
    {
        var result = ClassifyCheeseBatches([(0, 0.0, false), (12, 100.0, false), (12, -0.01, false), (12, 100.01, false)]);
        CollectionAssert.AreEqual(new string[] { "FRESCO", "STAGIONATO", "INVALID", "INVALID" }, result);
    }

    [TestMethod]
    public void CheeseBatches_ValidateBeforeRejectingAndRejectBeforeClassifying()
    {
        var result = ClassifyCheeseBatches([(-1, 80.0, true), (24, 101.0, true), (24, 80.0, true), (1, 80.0, true)]);
        CollectionAssert.AreEqual(new string[] { "INVALID", "INVALID", "REJECTED", "REJECTED" }, result);
    }

    [TestMethod]
    public void CheeseBatches_ReturnEmptyForNoBatches()
    {
        Assert.AreEqual(0, ClassifyCheeseBatches([]).Count);
    }

}

#if false // Sorgente originale integrale, escluso dalla compilazione dei test.
// Fonte: exams/consegne/f/nogarè_leonardo_exam_1.cs
/*
Esercizio 1 (25 Punti) — Stagionatura Formaggi

Scrivi la funzione:
List<string> ClassifyCheeseBatches(List<(int AgingMonths, double HumidityPercent, bool HasDefects)> batches)

La funzione riceve una lista di lotti di formaggio di un caseificio e restituisce una nuova lista con la categoria assegnata 
a ciascun lotto, nello stesso ordine, applicando le seguenti regole in ordine di priorità:

    Se AgingMonths < 0 oppure HumidityPercent < 0 oppure HumidityPercent > 100 → "INVALID".
    Se HasDefects == true → "REJECTED".
    Se AgingMonths >= 24 e HumidityPercent è compresa tra 75.0 e 85.0 (inclusi) → "RISERVA".
    Se AgingMonths >= 12 → "STAGIONATO".
    In tutti gli altri casi → "FRESCO".

Esempio:
Input:  [(30, 80.0, false), (18, 70.0, false), (6, 82.0, false), (28, 80.0, true), (-2, 80.0, false)]
Output: ["RISERVA", "STAGIONATO", "FRESCO", "REJECTED", "INVALID"]
*/

/*
PROVA DI INPUT/OUTPUT
List<(int, double, bool)> input = [(30, 80.0, false), (18, 70.0, false), (6, 82.0, false), (28, 80.0, true), (-2, 80.0, false)];
Console.WriteLine(String.Join("\n", ClassifyCheeseBatches(input)));
*/

List<string> ClassifyCheeseBatches(List<(int AgingMonths, double HumidityPercent, bool HasDefects)> batches)
{
    return batches
        .Select(batch =>                                                                                                    //per ogni batch
        {
            if(batch.AgingMonths < 0 || batch.HumidityPercent > 100) return "INVALID";                                      //verifico regola 1
            if(batch.HasDefects) return "REJECTED";                                                                         //verifico regola 2
            if(batch.AgingMonths >=24 && 75.0 <= batch.HumidityPercent && batch.HumidityPercent <= 85.0)  return "RISERVA"; //verifico regola 3
            if(batch.AgingMonths >= 12) return "STAGIONATO";                                                                //verifico regola 4
            return "FRESCO";                                                                                                //tutti gli altri casi
        })
        .ToList();                                                                                                          //converto in list.
}
#endif
