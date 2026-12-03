#:sdk MSTest.Sdk@4.5.2

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static ConsegnaStudente;

// 13 — MANIAS LUCA — Traccia A — Esercizio 2
// Adattamento: classe contenitore e modificatori public static.
// Fonte: exams/consegne/a/Manias_Luca_Exam_2.cs
// Intervento (−3) — Aggiunto al risultato l’ultimo blocco già contato dal ciclo.
public static class ConsegnaStudente
{
    public static List<(string Note, int Count)> CompressMelody(List<string> notes)
    {
        var compressedNotes = new List<(string Note, int Count)>();
        if (notes.Count == 0)
        {
            return compressedNotes;
        }
        string currentNote = notes[0];
        int count = 1;
        for (int i = 1; i < notes.Count; i++)
        {
            if (notes[i] == currentNote)
            {
                count = count + 1;
            }
            else
            {
                compressedNotes.Add((currentNote, count));
                currentNote = notes[i];
                count = 1;
            }
        }
        compressedNotes.Add((currentNote, count));
        return compressedNotes;
    }
}

[TestClass]
public class Esercizio2Tests
{
    [TestMethod]
    public void CompressMelody_MatchesExample()
    {
        var result = CompressMelody(["DO", "DO", "DO", "RE", "MI", "MI", "DO"]);
        CollectionAssert.AreEqual(new (string, int)[] { ("DO", 3), ("RE", 1), ("MI", 2), ("DO", 1) }, result);
    }

    [TestMethod]
    public void CompressMelody_ReturnsSingleNote()
    {
        var result = CompressMelody(["RE"]);
        CollectionAssert.AreEqual(new (string, int)[] { ("RE", 1) }, result);
    }

    [TestMethod]
    public void CompressMelody_CountsOneRunThroughTheEnd()
    {
        var result = CompressMelody(["MI", "MI", "MI", "MI"]);
        CollectionAssert.AreEqual(new (string, int)[] { ("MI", 4) }, result);
    }

    [TestMethod]
    public void CompressMelody_PreservesCaseAndRepeatedRuns()
    {
        var result = CompressMelody(["DO", "do", "do", "DO", "DO"]);
        CollectionAssert.AreEqual(new (string, int)[] { ("DO", 1), ("do", 2), ("DO", 2) }, result);
    }

    [TestMethod]
    public void CompressMelody_PreservesOrderOfDistinctNotes()
    {
        var result = CompressMelody(["SOL", "DO", "FA"]);
        CollectionAssert.AreEqual(new (string, int)[] { ("SOL", 1), ("DO", 1), ("FA", 1) }, result);
    }

    [TestMethod]
    public void CompressMelody_ReturnsEmptyForNoNotes()
    {
        Assert.AreEqual(0, CompressMelody([]).Count);
    }

}

#if false // Sorgente originale integrale, escluso dalla compilazione dei test.
// Fonte: exams/consegne/a/Manias_Luca_Exam_2.cs
/*
Esercizio 2 (40 Punti) — Compressione di una Melodia

Un software musicale vuole comprimere una sequenza di note 
raggruppando esclusivamente le note consecutive uguali in coppie (Note, Count).
L'ordine originale della melodia deve essere preservato: 
se una nota ricompare più avanti dopo almeno una nota diversa, 
apre un nuovo blocco separato.
Il confronto tra note è esatto (case-sensitive).
Se la lista in input è vuota, restituisce una lista vuota.

Esempio:
Input:  ["DO", "DO", "DO", "RE", "MI", "MI", "DO"]
Output: [("DO", 3), ("RE", 1), ("MI", 2), ("DO", 1)]
*/

static List<(string Note, int Count)> CompressMelody(List<string> notes)
{
    var compressedNotes = new List<(string Note, int Count)>();
    if (notes.Count == 0)
    {
        return compressedNotes;
    }
    string currentNote = notes[0];
    int count = 1;
    for (int i = 1; i < notes.Count; i++)
    {
        if (notes[i] == currentNote)
        {
            count = count + 1;
        }
        else
        {
            compressedNotes.Add((currentNote, count));
            currentNote = notes[i];
            count = 1;
        }
    }
    return compressedNotes;
}
#endif
