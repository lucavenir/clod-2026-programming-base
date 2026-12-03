#:sdk MSTest.Sdk@4.5.2

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static ConsegnaStudente;

// 05 — CHAKICH MOHAMAD — Traccia E — Esercizio 2
// Consegna in bianco.
public static class ConsegnaStudente
{
#error Esercizio 2 consegnato in bianco: nessuna implementazione da verificare.
}

[TestClass]
public class Esercizio2Tests
{
    [TestMethod]
    public void MinimalChange_MatchesExample()
    {
        var result = ComputeMinimalChange(287);

        Assert.AreEqual(6, result.Count);
        Assert.AreEqual(1, result[200]);
        Assert.AreEqual(1, result[50]);
        Assert.AreEqual(1, result[20]);
        Assert.AreEqual(1, result[10]);
        Assert.AreEqual(1, result[5]);
        Assert.AreEqual(1, result[2]);
    }

    [TestMethod]
    public void MinimalChange_UsesOnlyTheNeededDenominationForExactMultiple()
    {
        var result = ComputeMinimalChange(600);

        Assert.AreEqual(1, result.Count);
        Assert.AreEqual(3, result[200]);
    }

    [TestMethod]
    public void MinimalChange_UsesOneCentForOddRemainder()
    {
        var result = ComputeMinimalChange(3);

        Assert.AreEqual(2, result.Count);
        Assert.AreEqual(1, result[2]);
        Assert.AreEqual(1, result[1]);
    }

    [TestMethod]
    public void MinimalChange_UsesOneHundredAndMultipleSmallerCoins()
    {
        var result = ComputeMinimalChange(199);

        Assert.AreEqual(5, result.Count);
        Assert.AreEqual(1, result[100]);
        Assert.AreEqual(1, result[50]);
        Assert.AreEqual(2, result[20]);
        Assert.AreEqual(1, result[5]);
        Assert.AreEqual(2, result[2]);
    }

    [TestMethod]
    public void MinimalChange_UsesOneCoinForExactDenomination()
    {
        var result = ComputeMinimalChange(50);

        Assert.AreEqual(1, result.Count);
        Assert.AreEqual(1, result[50]);
    }

    [TestMethod]
    public void MinimalChange_ReturnsEmptyForZero()
    {
        Assert.AreEqual(0, ComputeMinimalChange(0).Count);
    }

    [TestMethod]
    public void MinimalChange_ReturnsEmptyForNegativeAmount()
    {
        Assert.AreEqual(0, ComputeMinimalChange(-1).Count);
    }

}
