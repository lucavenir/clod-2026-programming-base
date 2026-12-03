#:sdk MSTest.Sdk@4.5.2

// Incollare le funzioni nella classe dello studente e selezionarla qui.
using static A_AKI_KOMI;

public static class A_AKI_KOMI
{
    public static List<double> CalculateCinemaTicketPrices(List<(int Age, bool IsStudent, bool IsWeekend)> requests)
        => throw new AssertInconclusiveException("Consegna da inserire per l’esercizio 1.");

    public static List<(string Note, int Count)> CompressMelody(List<string> notes)
        => throw new AssertInconclusiveException("Consegna da inserire per l’esercizio 2.");

    public static Dictionary<string, int> CalculateGuildScores(List<(string Player, string Guild, int Points, bool IsDisqualified)> matches)
        => throw new AssertInconclusiveException("Consegna da inserire per l’esercizio 3.");
}
public static class A_DE_MARCHI
{

}
public static class A_MANIAS
{

}
public static class A_PARO
{

}

[TestClass]
public class TrackATests
{
    // Esercizio 1 — Biglietteria del Cinema
    [TestMethod]
    public void CinemaPrices_MatchExample()
    {
        var result = CalculateCinemaTicketPrices([(10, false, false), (22, true, true), (70, false, true), (-3, false, false)]);
        CollectionAssert.AreEqual(new double[] { 5.0, 9.0, 7.5, -1.0 }, result);
    }

    [TestMethod]
    public void CinemaPrices_UseAgeBoundaries()
    {
        var result = CalculateCinemaTicketPrices([(0, true, false), (11, true, false), (12, false, false), (12, true, false),
             (64, true, false), (64, false, false), (65, true, false)]);
        CollectionAssert.AreEqual(new double[] { 5.0, 5.0, 10.0, 7.5, 7.5, 10.0, 6.0 }, result);
    }

    [TestMethod]
    public void CinemaPrices_ApplyWeekendFeeToEveryValidAgeGroup()
    {
        var result = CalculateCinemaTicketPrices([(11, true, true), (12, false, true), (64, true, true), (65, true, true)]);
        CollectionAssert.AreEqual(new double[] { 6.5, 11.5, 9.0, 7.5 }, result);
    }

    [TestMethod]
    public void CinemaPrices_KeepInvalidPriceWithWeekendAndStudentFlags()
    {
        var result = CalculateCinemaTicketPrices([(-1, true, true)]);
        CollectionAssert.AreEqual(new double[] { -1.0 }, result);
    }

    [TestMethod]
    public void CinemaPrices_ReturnEmptyForNoRequests()
    {
        Assert.AreEqual(0, CalculateCinemaTicketPrices([]).Count);
    }

    // Esercizio 2 — Compressione di una Melodia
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

    // Esercizio 3 — Torneo di Giochi da Tavolo
    [TestMethod]
    public void GuildScores_MatchExample()
    {
        var result = CalculateGuildScores([("Anna", "Lupi", 10, false), ("Marco", "Lupi", 5, true), ("Luca", "Corvi", -3, false),
             ("Sara", "Lupi", 8, false), ("Paolo", "Orsi", 12, false)]);

        Assert.AreEqual(2, result.Count);
        Assert.AreEqual(18, result["Lupi"]);
        Assert.AreEqual(12, result["Orsi"]);
    }

    [TestMethod]
    public void GuildScores_IncludeGuildWithOnlyZeroPoints()
    {
        var result = CalculateGuildScores([("Anna", "Corvi", 0, false), ("Luca", "Corvi", -2, false)]);

        Assert.AreEqual(1, result.Count);
        Assert.AreEqual(0, result["Corvi"]);
    }

    [TestMethod]
    public void GuildScores_SumEveryValidMatchIncludingRepeatPlayers()
    {
        var result = CalculateGuildScores([("Anna", "Lupi", 4, false), ("Paolo", "Orsi", 6, false), ("Anna", "Lupi", 4, false),
             ("Anna", "Lupi", 9, true), ("Sara", "Lupi", -3, false), ("Paolo", "Orsi", 3, false)]);

        Assert.AreEqual(2, result.Count);
        Assert.AreEqual(8, result["Lupi"]);
        Assert.AreEqual(9, result["Orsi"]);
    }

    [TestMethod]
    public void GuildScores_OmitGuildsWithoutValidMatches()
    {
        Assert.AreEqual(0, CalculateGuildScores([("Anna", "Lupi", 4, true), ("Paolo", "Orsi", -1, false)]).Count);
    }

    [TestMethod]
    public void GuildScores_ReturnEmptyForNoMatches()
    {
        Assert.AreEqual(0, CalculateGuildScores([]).Count);
    }
}
