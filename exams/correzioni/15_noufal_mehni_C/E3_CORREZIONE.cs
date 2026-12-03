#:sdk MSTest.Sdk@4.5.2

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static ConsegnaStudente;

// 15 — MEHNI NOUFAL — Traccia C — Esercizio 3
// Nessun file consegnato per questo esercizio.
public static class ConsegnaStudente
{
#error Esercizio 3 non consegnato: nessuna implementazione da verificare.
}

[TestClass]
public class Esercizio3Tests
{
    [TestMethod]
    public void HardTrailsReport_MatchesExample()
    {
        var result = BuildHardTrailsReport(["Sentiero del Bosco", "Cresta Nord", "Passo Alto", "Val Verde", "Cima Bianca"],
            [450, 1100, 800, 1250, 1400], [true, true, true, true, false]);
        CollectionAssert.AreEqual(new string[] { "Cresta Nord [HARD] (+1100m)", "Passo Alto [HARD] (+800m)", "Val Verde [EXPERT] (+1250m)" }, result);
    }

    [TestMethod]
    public void HardTrailsReport_FormatsClassesAtBoundariesAndPreservesOrder()
    {
        var result = BuildHardTrailsReport(["Expert", "Hard alto", "Hard basso"], [1200, 1199, 800], [true, true, true]);
        CollectionAssert.AreEqual(new string[] { "Expert [EXPERT] (+1200m)", "Hard alto [HARD] (+1199m)", "Hard basso [HARD] (+800m)" }, result);
    }

    [TestMethod]
    public void HardTrailsReport_UsesOkClassFrom600Through799()
    {
        var result = BuildHardTrailsReport(["Sotto soglia", "Minimo", "Massimo", "Chiuso"],
            [599, 600, 799, 700], [true, true, true, false]);

        CollectionAssert.AreEqual(new[] { "Minimo [OK] (+600m)", "Massimo [OK] (+799m)" }, result);
    }

    [TestMethod]
    public void HardTrailsReport_ReturnsEmptyWhenNoTrailQualifies()
    {
        Assert.AreEqual(0, BuildHardTrailsReport(["Corto", "Chiuso"], [599, 1200], [true, false]).Count);
    }

    [TestMethod]
    public void HardTrailsReport_ReturnsEmptyForEmptyLists()
    {
        Assert.AreEqual(0, BuildHardTrailsReport([], [], []).Count);
    }
}
