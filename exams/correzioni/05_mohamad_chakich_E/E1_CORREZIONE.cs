#:sdk MSTest.Sdk@4.5.2

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static ConsegnaStudente;

// 05 — CHAKICH MOHAMAD — Traccia E — Esercizio 1
// Consegna in bianco.
public static class ConsegnaStudente
{
#error Esercizio 1 consegnato in bianco: nessuna implementazione da verificare.
}

[TestClass]
public class Esercizio1Tests
{
    [TestMethod]
    public void LibraryFines_MatchExample()
    {
        var result = CalculateLibraryFines([(0, false, false), (4, false, false), (8, false, true), (6, true, false), (-1, false, false)]);
        CollectionAssert.AreEqual(new double[] { 0.0, 2.0, 2.75, 7.0, -1.0 }, result);
    }

    [TestMethod]
    public void LibraryFines_ChangeRateAfterDayFive()
    {
        var result = CalculateLibraryFines([(1, false, false), (5, false, false), (6, false, false)]);
        CollectionAssert.AreEqual(new double[] { 0.5, 2.5, 3.5 }, result);
    }

    [TestMethod]
    public void LibraryFines_DoubleRareBookFineEvenOnFirstOffense()
    {
        var result = CalculateLibraryFines([(5, true, true), (6, true, true), (5, false, true), (6, false, true)]);
        CollectionAssert.AreEqual(new double[] { 5.0, 7.0, 1.25, 1.75 }, result);
    }

    [TestMethod]
    public void LibraryFines_HandleZeroAndInvalidWithBothFlags()
    {
        var result = CalculateLibraryFines([(0, true, true), (-1, true, true)]);
        CollectionAssert.AreEqual(new double[] { 0.0, -1.0 }, result);
    }

    [TestMethod]
    public void LibraryFines_ReturnEmptyForNoReturns()
    {
        Assert.AreEqual(0, CalculateLibraryFines([]).Count);
    }

}
