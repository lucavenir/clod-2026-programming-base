#:sdk MSTest.Sdk@4.5.2

// Incollare le funzioni nella classe dello studente e selezionarla qui.
using static E_CHAKICH;

public static class E_CHAKICH
{
    public static List<double> CalculateLibraryFines(List<(int DaysLate, bool IsRareBook, bool IsFirstOffense)> returns)
        => throw new AssertInconclusiveException("Consegna da inserire per l’esercizio 1.");

    public static Dictionary<int, int> ComputeMinimalChange(int amountCents)
        => throw new AssertInconclusiveException("Consegna da inserire per l’esercizio 2.");

    public static Dictionary<string, double> CalculateGateRevenues(List<(string Gate, string TicketCategory, double BasePrice, bool IsCancelled)> tickets)
        => throw new AssertInconclusiveException("Consegna da inserire per l’esercizio 3.");
}
public static class E_GRIZZO
{

}
public static class E_NERI
{

}
public static class E_SPINA
{

}

[TestClass]
public class TrackETests
{
    // Esercizio 1 — Multe Biblioteca Civica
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

    // Esercizio 2 — Resto Minimo in Monete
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

    // Esercizio 3 — Incassi Biglietteria per Varco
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
