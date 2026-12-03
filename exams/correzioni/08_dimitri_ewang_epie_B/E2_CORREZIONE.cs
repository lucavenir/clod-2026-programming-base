#:sdk MSTest.Sdk@4.5.2

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static ConsegnaStudente;

// 08 — EPIE DIMITRI EWANG — Traccia B — Esercizio 2
// Il file consegnato contiene solo un commento.
// Fonte: exams/consegne/b/epie_dimitri_exam_2.cs
public static class ConsegnaStudente
{
#error Esercizio 2 consegnato in bianco: nessuna implementazione da verificare.
}

[TestClass]
public class Esercizio2Tests
{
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

}

#if false // Sorgente originale integrale, escluso dalla compilazione dei test.
// Fonte: exams/consegne/b/epie_dimitri_exam_2.cs
/*
    Esercizio 2

*/

#endif
