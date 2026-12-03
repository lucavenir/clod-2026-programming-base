#:sdk MSTest.Sdk@4.5.2

// Incollare le funzioni nella classe dello studente e selezionarla qui.
using static F_CILUFFO;

public static class F_CILUFFO
{
    public static List<string> ClassifyCheeseBatches(List<(int AgingMonths, double HumidityPercent, bool HasDefects)> batches)
        => throw new AssertInconclusiveException("Consegna da inserire per l’esercizio 1.");

    public static int SimulateWaterTank(int capacityLiters, int initialLiters, List<int> dailyChanges)
        => throw new AssertInconclusiveException("Consegna da inserire per l’esercizio 2.");

    public static Dictionary<string, double> FindLowStockBooks(Dictionary<string, (int CurrentCopies, int MaxCopies)> inventory)
        => throw new AssertInconclusiveException("Consegna da inserire per l’esercizio 3.");
}
public static class F_LACCHIN
{

}
public static class F_NOGARÈ
{

}
public static class F_TEGON
{

}

[TestClass]
public class TrackFTests
{
    // Esercizio 1 — Stagionatura Formaggi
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

    // Esercizio 2 — Serbatoio dell’Orto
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

    // Esercizio 3 — Allerta Scorte Libreria
    [TestMethod]
    public void LowStockBooks_MatchExample()
    {
        var result = FindLowStockBooks(new()
            {
                ["Il Nome della Rosa"] = (4, 20), ["Dune"] = (15, 20),
                ["1984"] = (5, 20), ["Guida Galattica"] = (0, 10)
            });

        Assert.AreEqual(3, result.Count);
        Assert.AreEqual(20.0, result["Il Nome della Rosa"], 0.000001);
        Assert.AreEqual(25.0, result["1984"], 0.000001);
        Assert.AreEqual(0.0, result["Guida Galattica"], 0.000001);
    }

    [TestMethod]
    public void LowStockBooks_UseFractionalPercentageWithoutRoundingThreshold()
    {
        var result = FindLowStockBooks(new()
            {
                ["Nearly low"] = (25, 99), ["Below threshold"] = (1, 7), ["At threshold"] = (1, 4)
            });

        Assert.AreEqual(2, result.Count);
        Assert.AreEqual(100.0 / 7, result["Below threshold"], 0.000001);
        Assert.AreEqual(25.0, result["At threshold"], 0.000001);
    }

    [TestMethod]
    public void LowStockBooks_SkipZeroAndNegativeCapacity()
    {
        var result = FindLowStockBooks(new() { ["A"] = (0, 0), ["B"] = (1, -4), ["C"] = (2, 10) });

        Assert.AreEqual(1, result.Count);
        Assert.AreEqual(20.0, result["C"], 0.000001);
    }

    [TestMethod]
    public void LowStockBooks_ReturnEmptyWhenAllBooksAreAboveThreshold()
    {
        Assert.AreEqual(0, FindLowStockBooks(new() { ["A"] = (2, 7), ["B"] = (5, 5) }).Count);
    }

    [TestMethod]
    public void LowStockBooks_ReturnEmptyForEmptyInventory()
    {
        Assert.AreEqual(0, FindLowStockBooks(new()).Count);
    }
}
