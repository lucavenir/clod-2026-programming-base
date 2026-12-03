#:sdk MSTest.Sdk@4.5.2

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static ConsegnaStudente;

// 01 — AKI KOMI SYLVAIN — Traccia A — Esercizio 2
// Nessun file consegnato per questo esercizio.
public static class ConsegnaStudente
{
#error Esercizio 2 non consegnato: nessuna implementazione da verificare.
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
