#:sdk MSTest.Sdk@4.5.2

// Incollare le funzioni nella classe dello studente e selezionarla qui.
using static B_BON;

public static class B_BON
{
    public static List<double> CalculateParkingFees(List<(int Hours, bool IsResident, bool IsElectric)> stays)
        => throw new AssertInconclusiveException("Consegna da inserire per l’esercizio 1.");

    public static int CalculateElevatorEnergy(int startFloor, List<int> requestedFloors)
        => throw new AssertInconclusiveException("Consegna da inserire per l’esercizio 2.");

    public static Dictionary<string, List<string>> GroupAvailableVinylsByGenre(List<(string Title, string Genre, int Stock)> catalog)
        => throw new AssertInconclusiveException("Consegna da inserire per l’esercizio 3.");
}
public static class B_EPIE
{

}
public static class B_MASTRO
{

}
public static class B_PINATO
{

}

[TestClass]
public class TrackBTests
{
    // Esercizio 1 — Tariffa Parcheggio
    [TestMethod]
    public void ParkingFees_MatchExample()
    {
        var result = CalculateParkingFees([(1, false, false), (4, true, false), (12, false, true), (-2, false, false)]);
        CollectionAssert.AreEqual(new double[] { 2.0, 5.25, 7.5, -1.0 }, result);
    }

    [TestMethod]
    public void ParkingFees_UseFirstAndAdditionalHourRates()
    {
        var result = CalculateParkingFees([(0, true, true), (1, false, false), (2, false, false), (3, false, false)]);
        CollectionAssert.AreEqual(new double[] { 0.0, 2.0, 4.0, 5.5 }, result);
    }

    [TestMethod]
    public void ParkingFees_CapBaseFeeBeforeDiscounts()
    {
        var result = CalculateParkingFees([(9, false, false), (10, false, false), (10, true, false), (24, false, true)]);
        CollectionAssert.AreEqual(new double[] { 14.5, 15.0, 11.25, 7.5 }, result);
    }

    [TestMethod]
    public void ParkingFees_GiveElectricDiscountPriorityOverResidentDiscount()
    {
        var result = CalculateParkingFees([(3, true, true), (3, false, true), (3, true, false)]);
        CollectionAssert.AreEqual(new double[] { 2.75, 2.75, 4.125 }, result);
    }

    [TestMethod]
    public void ParkingFees_KeepInvalidFeeWithDiscountFlags()
    {
        var result = CalculateParkingFees([(-1, true, true)]);
        CollectionAssert.AreEqual(new double[] { -1.0 }, result);
    }

    [TestMethod]
    public void ParkingFees_ReturnEmptyForNoStays()
    {
        Assert.AreEqual(0, CalculateParkingFees([]).Count);
    }

    // Esercizio 2 — Consumo Energetico
    [TestMethod]
    public void ElevatorEnergy_MatchesExample()
    {
        Assert.AreEqual(26, CalculateElevatorEnergy(1, [4, 4, 2, 5]));
    }

    [TestMethod]
    public void ElevatorEnergy_IsZeroForNoRequests()
    {
        Assert.AreEqual(0, CalculateElevatorEnergy(3, []));
    }

    [TestMethod]
    public void ElevatorEnergy_IsZeroForRepeatedCurrentFloor()
    {
        Assert.AreEqual(0, CalculateElevatorEnergy(3, [3, 3, 3]));
    }

    [TestMethod]
    public void ElevatorEnergy_ChargesThreePerFloorUpAndDoorsOnce()
    {
        Assert.AreEqual(14, CalculateElevatorEnergy(2, [6]));
    }

    [TestMethod]
    public void ElevatorEnergy_ChargesOnePerFloorDownIncludingBasement()
    {
        Assert.AreEqual(6, CalculateElevatorEnergy(2, [-2]));
    }

    [TestMethod]
    public void ElevatorEnergy_ServesRequestsInOrderAndUpdatesCurrentFloor()
    {
        Assert.AreEqual(20, CalculateElevatorEnergy(-2, [0, -1, -1, 0, -2]));
    }

    // Esercizio 3 — Catalogo Vinili per Genere
    [TestMethod]
    public void AvailableVinyls_MatchExample()
    {
        var result = GroupAvailableVinylsByGenre([("  Kind of Blue ", "jazz", 3), ("Abbey Road", "Rock", 0),
            ("Dark Side", " rock ", 2), ("A Love Supreme", "JAZZ", 1)]);

        Assert.AreEqual(2, result.Count);
        CollectionAssert.AreEqual(new[] { "Kind of Blue (3 copie)", "A Love Supreme [ULTIMA COPIA]" }, result["JAZZ"]);
        CollectionAssert.AreEqual(new[] { "Dark Side (2 copie)" }, result["ROCK"]);
    }

    [TestMethod]
    public void AvailableVinyls_PreserveOrderAndDuplicatesWithinNormalizedGenre()
    {
        var result = GroupAvailableVinylsByGenre([("  Zeta ", " soft rock ", 2), ("Out", "Pop", -1),
            (" Alpha  Beta ", "Soft Rock", 1), ("Zeta", "SOFT ROCK", 2), ("Rest", "Pop", 0)]);

        Assert.AreEqual(1, result.Count);
        CollectionAssert.AreEqual(new[] { "Zeta (2 copie)", "Alpha  Beta [ULTIMA COPIA]", "Zeta (2 copie)" },
            result["SOFT ROCK"]);
    }

    [TestMethod]
    public void AvailableVinyls_OmitGenresWithOnlyNonPositiveStock()
    {
        Assert.AreEqual(0, GroupAvailableVinylsByGenre([("A", "Pop", 0), ("B", "Jazz", -2)]).Count);
    }

    [TestMethod]
    public void AvailableVinyls_ReturnEmptyForEmptyCatalog()
    {
        Assert.AreEqual(0, GroupAvailableVinylsByGenre([]).Count);
    }
}
