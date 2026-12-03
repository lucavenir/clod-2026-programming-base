#:sdk MSTest.Sdk@4.5.2

// Incollare le funzioni nella classe dello studente e selezionarla qui.
using static D_CECHET;

public static class D_CECHET
{
    public static List<string> EvaluateEspressoShots(List<(int Seconds, int GramsOut, int TempCelsius)> shots)
        => throw new AssertInconclusiveException("Consegna da inserire per l’esercizio 1.");

    public static int CountRequiredBookBoxes(List<int> bookWeightsGrams, int maxBoxWeightGrams)
        => throw new AssertInconclusiveException("Consegna da inserire per l’esercizio 2.");

    public static List<string> DetectHardBrakings(List<(string Time, int SpeedKmh)> telemetry)
        => throw new AssertInconclusiveException("Consegna da inserire per l’esercizio 3.");
}
public static class D_GRATTONI
{

}
public static class D_NARDER
{

}
public static class D_SOLONYSHYN
{

}

[TestClass]
public class TrackDTests
{
    // Esercizio 1 — Controllo Qualità Caffè
    [TestMethod]
    public void EspressoShots_MatchExample()
    {
        var result = EvaluateEspressoShots([(27, 36, 93), (18, 30, 92), (35, 40, 91), (26, 35, 84), (0, 30, 92)]);
        CollectionAssert.AreEqual(new string[] { "JUST PERFECT", "UNDER_EXTRACTED", "OVER_EXTRACTED", "BAD_TEMP", "INVALID" }, result);
    }

    [TestMethod]
    public void EspressoShots_CheckTemperatureBoundaries()
    {
        var result = EvaluateEspressoShots([(27, 36, 69), (27, 36, 70), (27, 36, 87), (27, 36, 88),
             (27, 36, 96), (27, 36, 97), (27, 36, 105), (27, 36, 106)]);
        CollectionAssert.AreEqual(new string[] { "INVALID", "BAD_TEMP", "BAD_TEMP", "JUST PERFECT",
                "JUST PERFECT", "BAD_TEMP", "BAD_TEMP", "INVALID" }, result);
    }

    [TestMethod]
    public void EspressoShots_CheckTimeAndGramsIndependently()
    {
        var result = EvaluateEspressoShots([(21, 30, 93), (27, 24, 93), (22, 25, 93), (32, 45, 93), (33, 30, 93), (27, 46, 93)]);
        CollectionAssert.AreEqual(new string[] { "UNDER_EXTRACTED", "UNDER_EXTRACTED", "JUST PERFECT", "JUST PERFECT", "OVER_EXTRACTED", "OVER_EXTRACTED" }, result);
    }

    [TestMethod]
    public void EspressoShots_RespectPriorityOfOverlappingRules()
    {
        var result = EvaluateEspressoShots([(0, 46, 70), (33, 0, 105), (-1, 30, 93), (27, -1, 93), (21, 30, 87),
             (33, 46, 97), (21, 46, 93), (33, 24, 93)]);
        CollectionAssert.AreEqual(new string[] { "INVALID", "INVALID", "INVALID", "INVALID", "BAD_TEMP",
                "BAD_TEMP", "UNDER_EXTRACTED", "UNDER_EXTRACTED" }, result);
    }

    [TestMethod]
    public void EspressoShots_ReturnEmptyForNoShots()
    {
        Assert.AreEqual(0, EvaluateEspressoShots([]).Count);
    }

    // Esercizio 2 — Imballaggio Libri in Scatole
    [TestMethod]
    public void BookBoxes_MatchExample()
    {
        Assert.AreEqual(3, CountRequiredBookBoxes([400, 500, 300, 600, 200], 1000));
    }

    [TestMethod]
    public void BookBoxes_ReturnZeroForNoBooksWithValidCapacity()
    {
        Assert.AreEqual(0, CountRequiredBookBoxes([], 1000));
    }

    [TestMethod]
    public void BookBoxes_RejectZeroCapacityEvenWithoutBooks()
    {
        Assert.AreEqual(-1, CountRequiredBookBoxes([], 0));
    }

    [TestMethod]
    public void BookBoxes_RejectNegativeCapacity()
    {
        Assert.AreEqual(-1, CountRequiredBookBoxes([1], -10));
    }

    [TestMethod]
    public void BookBoxes_RejectZeroWeightEvenAfterValidBooks()
    {
        Assert.AreEqual(-1, CountRequiredBookBoxes([1000, 100, 0], 1000));
    }

    [TestMethod]
    public void BookBoxes_RejectNegativeWeight()
    {
        Assert.AreEqual(-1, CountRequiredBookBoxes([100, -1], 1000));
    }

    [TestMethod]
    public void BookBoxes_RejectBookAboveCapacity()
    {
        Assert.AreEqual(-1, CountRequiredBookBoxes([100, 1001], 1000));
    }

    [TestMethod]
    public void BookBoxes_AllowExactFitIncludingOneBookAtCapacity()
    {
        Assert.AreEqual(2, CountRequiredBookBoxes([400, 600, 1000], 1000));
    }

    [TestMethod]
    public void BookBoxes_KeepInputOrderEvenWhenReorderingWouldSaveABox()
    {
        Assert.AreEqual(3, CountRequiredBookBoxes([6, 6, 4, 4], 10));
    }

    [TestMethod]
    public void BookBoxes_KeepOneBoxWhenAllBooksFit()
    {
        Assert.AreEqual(1, CountRequiredBookBoxes([1, 2, 3], 10));
    }

    // Esercizio 3 — Rilevamento Frenate Brusche
    [TestMethod]
    public void HardBrakings_MatchExample()
    {
        var result = DetectHardBrakings([("09:00", 30), ("09:01", 28), ("09:02", 10), ("09:03", 25), ("09:04", 10)]);
        CollectionAssert.AreEqual(new string[] { "09:02", "09:04" }, result);
    }

    [TestMethod]
    public void HardBrakings_IncludeExactly15AndConsecutiveBrakings()
    {
        var result = DetectHardBrakings([("09:00", 60), ("09:01", 45), ("09:02", 30), ("09:03", 16), ("09:04", 0)]);
        CollectionAssert.AreEqual(new string[] { "09:01", "09:02", "09:04" }, result);
    }

    [TestMethod]
    public void HardBrakings_IgnoreAccelerationAndSmallerDrops()
    {
        Assert.AreEqual(0, DetectHardBrakings([("09:00", 10), ("09:01", 40), ("09:02", 26), ("09:03", 12), ("09:04", 12)]).Count);
    }

    [TestMethod]
    public void HardBrakings_ReturnEmptyForSingleReading()
    {
        Assert.AreEqual(0, DetectHardBrakings([("09:00", 30)]).Count);
    }

    [TestMethod]
    public void HardBrakings_ReturnEmptyForNoReadings()
    {
        Assert.AreEqual(0, DetectHardBrakings([]).Count);
    }
}
