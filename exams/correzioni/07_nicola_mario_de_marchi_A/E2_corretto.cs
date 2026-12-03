#:sdk MSTest.Sdk@4.5.2

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static ConsegnaStudente;

// 07 — DE MARCHI NICOLA MARIO — Traccia A — Esercizio 2
// Adattamento: classe contenitore e modificatori public static.
// Fonte: exams/consegne/a/demarchi_nicolamario_exam_2.cs
// Intervento (−2) — Gestito il caso di una sola nota, quando il ciclo sulle coppie non parte.
public static class ConsegnaStudente
{
    public static List<(string Note, int Count)> CompressMelody(List<string> notes)
    {
        List<(string Note, int Count)> result = [];
        if (notes.Count == 1)
        {
            result.Add((notes[0], 1));
        }

        int c = 1;
        for(int i = 0; i<notes.Count()-1; i++)
        {
           if(notes[i+1] == notes[i])
            {
                c++;
                if(notes.Count()-1 == i)
                {
                    result.Add((notes[i],c));
                }
            }
            else
            {
                result.Add((notes[i],c));
                c = 1;
            }
            if(i+1 == notes.Count() - 1)
            {
                result.Add((notes[i+1],c));
            }
        }
        return result;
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
// Fonte: exams/consegne/a/demarchi_nicolamario_exam_2.cs
List<string> Input = ["DO", "DO", "DO", "RE", "MI", "MI", "DO"];

List<(string,int)> result = CompressMelody(Input);
Console.WriteLine(string.Join("\n" , result));

List<(string Note, int Count)> CompressMelody(List<string> notes)
{
    List<(string Note, int Count)> result = [];
    int c = 1;
    for(int i = 0; i<notes.Count()-1; i++)
    {
       if(notes[i+1] == notes[i])
        {
            c++;
            if(notes.Count()-1 == i)
            {
                result.Add((notes[i],c));
            }
        }
        else
        {
            result.Add((notes[i],c));
            c = 1;
        }
        if(i+1 == notes.Count() - 1)
        {
            result.Add((notes[i+1],c));
        }
    }
    return result;
}
#endif
