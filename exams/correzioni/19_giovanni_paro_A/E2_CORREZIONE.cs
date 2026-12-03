#:sdk MSTest.Sdk@4.5.2

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static ConsegnaStudente;

// 19 — PARO GIOVANNI — Traccia A — Esercizio 2
// Adattamento: classe contenitore e modificatori public static.
// Fonte: exams/consegne/a/paro_giovanni_exam_2.cs
public static class ConsegnaStudente
{
    public static List<(string Note, int Count)> CompressMelody(List<string> notes)
    {
        List<(string Note, int Count)> result = [];
        int counter=0;
        for(int i=0; i < notes.Count; i++)
        {
            if (notes[i] == notes.Count(-1))
            {
                counter++;
                result.Add(notes[i]);
                result.Add(counter);
            }
        }
        return (result,counter);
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
// Fonte: exams/consegne/a/paro_giovanni_exam_2.cs
List<string> notes=["DO", "DO", "DO", "RE", "MI", "MI", "DO"];

List<(string Note, int Count)> CompressMelody(List<string> notes)
{
    List<(string Note, int Count)> result = [];
    int counter=0;
    for(int i=0; i < notes.Count; i++)
    {
        if (notes[i] == notes.Count(-1))
        {
            counter++;
            result.Add(notes[i]);
            result.Add(counter);
        }
    }
    return (result,counter);
}
#endif
