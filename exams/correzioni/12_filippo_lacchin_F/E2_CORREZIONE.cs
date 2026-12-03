#:sdk MSTest.Sdk@4.5.2

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static ConsegnaStudente;

// 12 — LACCHIN FILIPPO — Traccia F — Esercizio 2
// Nessun file consegnato per questo esercizio.
public static class ConsegnaStudente
{
#error Esercizio 2 non consegnato: nessuna implementazione da verificare.
}

[TestClass]
public class Esercizio2Tests
{
    [TestMethod]
    public void WaterTank_MatchesExample()
    {
        Assert.AreEqual(20, SimulateWaterTank(100, 60, [50, -30, 40, -90, 20]));
    }

    [TestMethod]
    public void WaterTank_ReturnsZeroWhenNoChangesOccur()
    {
        Assert.AreEqual(0, SimulateWaterTank(100, 100, []));
    }

    [TestMethod]
    public void WaterTank_DoesNotWasteWaterWhenItExactlyReachesCapacityOrZero()
    {
        Assert.AreEqual(0, SimulateWaterTank(10, 3, [7, 0, -10, 10]));
    }

    [TestMethod]
    public void WaterTank_SumsOverflowsAndKeepsLevelAtCapacity()
    {
        Assert.AreEqual(7, SimulateWaterTank(10, 9, [3, 4, -5, 6]));
    }

    [TestMethod]
    public void WaterTank_ClampsNegativeLevelBeforeApplyingNextChange()
    {
        Assert.AreEqual(2, SimulateWaterTank(10, 3, [-7, 12]));
    }

    [TestMethod]
    public void WaterTank_DoesNotAddWaterShortageToOverflow()
    {
        Assert.AreEqual(0, SimulateWaterTank(10, 3, [-7, 2, -15]));
    }

    [TestMethod]
    public void WaterTank_WithZeroCapacityWastesEachPositiveChange()
    {
        Assert.AreEqual(5, SimulateWaterTank(0, 0, [3, -5, 2, 0]));
    }

}
