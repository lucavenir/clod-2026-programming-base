#:sdk MSTest.Sdk@4.5.2

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static ConsegnaStudente;

// 05 — CHAKICH MOHAMAD — Traccia E — Esercizio 3
// Consegna in bianco.
public static class ConsegnaStudente
{
#error Esercizio 3 consegnato in bianco: nessuna implementazione da verificare.
}

[TestClass]
public class Esercizio3Tests
{
    [TestMethod]
    public void GateRevenues_MatchExample()
    {
        var result = CalculateGateRevenues([(" nord ", "Standard", 50.0, false), ("Sud", "VIP", 100.0, true),
             ("Nord", "vip", 50.0, false), ("Est", "Standard", 40.0, false), ("EST", "Standard", -10.0, false)]);

        Assert.AreEqual(2, result.Count);
        Assert.AreEqual(110.0, result["NORD"], 0.000001);
        Assert.AreEqual(40.0, result["EST"], 0.000001);
    }

    [TestMethod]
    public void GateRevenues_NormalizeGatesAndApplyVipSurchargeIgnoringCase()
    {
        var result = CalculateGateRevenues([(" nord est ", "vIp", 2.25, false), ("NORD EST", "Guest", 0.99, false),
             ("Nord est", "VIP", 0.10, false), (" Sud ", "VIPER", 2.0, false)]);

        Assert.AreEqual(2, result.Count);
        Assert.AreEqual(3.81, result["NORD EST"], 0.000001);
        Assert.AreEqual(2.0, result["SUD"], 0.000001);
    }

    [TestMethod]
    public void GateRevenues_IgnoreInvalidTicketsEvenAtAnExistingGate()
    {
        var result = CalculateGateRevenues([("Nord", "VIP", 4.0, false), (" nord ", "VIP", 2.0, true),
             ("Nord", "Standard", -1.0, false), ("Est", "VIP", 0.0, false)]);

        Assert.AreEqual(1, result.Count);
        Assert.AreEqual(4.8, result["NORD"], 0.000001);
    }

    [TestMethod]
    public void GateRevenues_OmitAllGatesWithoutValidTickets()
    {
        Assert.AreEqual(0, CalculateGateRevenues([("Nord", "VIP", 3.0, true), ("Est", "VIP", 0.0, false), ("Sud", "Standard", -1.0, false)]).Count);
    }

    [TestMethod]
    public void GateRevenues_ReturnEmptyForNoTickets()
    {
        Assert.AreEqual(0, CalculateGateRevenues([]).Count);
    }
}
