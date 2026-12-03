#:sdk MSTest.Sdk@4.5.2

// Incollare le funzioni nella classe dello studente e selezionarla qui.
using static C_CALÒ;

public static class C_CALÒ
{
    public static List<double> CalculateBakeryShippingCosts(List<(int OrderAmount, int DistanceKm, bool IsExpress)> orders)
        => throw new AssertInconclusiveException("Consegna da inserire per l’esercizio 1.");

    public static int FindLongestGoodWeatherStreak(List<(int TempCelsius, bool IsRaining)> forecast)
        => throw new AssertInconclusiveException("Consegna da inserire per l’esercizio 2.");

    public static List<string> BuildHardTrailsReport(List<string> trailNames, List<int> elevationGainsMeters, List<bool> isOpen)
        => throw new AssertInconclusiveException("Consegna da inserire per l’esercizio 3.");
}
public static class C_FRANZONI
{

}
public static class C_MEHNI
{

}
public static class C_SANTONI
{

}

[TestClass]
public class TrackCTests
{
    // Esercizio 1 — Spedizioni Pasticceria
    [TestMethod]
    public void BakeryShipping_MatchesExample()
    {
        var result = CalculateBakeryShippingCosts([(60, 10, false), (30, 4, false), (25, 12, true), (55, 20, true), (-5, 3, false)]);
        CollectionAssert.AreEqual(new double[] { 0.0, 3.0, 10.0, 4.0, -1.0 }, result);
    }

    [TestMethod]
    public void BakeryShipping_UsesInclusiveDistanceBoundaries()
    {
        var result = CalculateBakeryShippingCosts([(0, 0, false), (49, 5, false), (49, 6, false), (49, 15, false), (49, 16, false)]);
        CollectionAssert.AreEqual(new double[] { 3.0, 3.0, 6.0, 6.0, 10.0 }, result);
    }

    [TestMethod]
    public void BakeryShipping_MakesBaseCostFreeStartingAtFiftyEuros()
    {
        var result = CalculateBakeryShippingCosts([(49, 16, true), (50, 16, true), (50, 16, false), (49, 5, true)]);
        CollectionAssert.AreEqual(new double[] { 14.0, 4.0, 0.0, 7.0 }, result);
    }

    [TestMethod]
    public void BakeryShipping_RejectsEitherNegativeFieldBeforeApplyingOtherRules()
    {
        var result = CalculateBakeryShippingCosts([(-1, 5, true), (50, -1, true), (-1, -1, false)]);
        CollectionAssert.AreEqual(new double[] { -1.0, -1.0, -1.0 }, result);
    }

    [TestMethod]
    public void BakeryShipping_ReturnsEmptyForNoOrders()
    {
        Assert.AreEqual(0, CalculateBakeryShippingCosts([]).Count);
    }

    // Esercizio 2 — Striscia Meteo Ideale
    [TestMethod]
    public void GoodWeatherStreak_MatchesExample()
    {
        Assert.AreEqual(3, FindLongestGoodWeatherStreak([(20, false), (25, false), (19, true), (22, false), (28, false), (18, false), (30, false)]));
    }

    [TestMethod]
    public void GoodWeatherStreak_IsZeroForEmptyForecast()
    {
        Assert.AreEqual(0, FindLongestGoodWeatherStreak([]));
    }

    [TestMethod]
    public void GoodWeatherStreak_IsZeroWhenEveryDayFails()
    {
        Assert.AreEqual(0, FindLongestGoodWeatherStreak([(17, false), (29, false), (23, true)]));
    }

    [TestMethod]
    public void GoodWeatherStreak_IncludesBothTemperatureBoundaries()
    {
        Assert.AreEqual(3, FindLongestGoodWeatherStreak([(18, false), (28, false), (20, false)]));
    }

    [TestMethod]
    public void GoodWeatherStreak_PreservesLongestRunWhenFinalRunIsShorter()
    {
        Assert.AreEqual(3, FindLongestGoodWeatherStreak([(18, false), (19, false), (20, false), (28, true), (21, false)]));
    }

    [TestMethod]
    public void GoodWeatherStreak_CountsLongestRunAtEnd()
    {
        Assert.AreEqual(2, FindLongestGoodWeatherStreak([(22, false), (29, false), (17, false), (20, false), (24, false)]));
    }

    [TestMethod]
    public void GoodWeatherStreak_ResetsOnEachNonIdealDay()
    {
        Assert.AreEqual(1, FindLongestGoodWeatherStreak([(20, false), (17, false), (21, false), (29, false), (22, false), (22, true), (23, false)]));
    }

    // Esercizio 3 — Report Sentieri Impegnativi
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
