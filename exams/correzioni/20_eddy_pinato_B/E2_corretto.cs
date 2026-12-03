#:sdk MSTest.Sdk@4.5.2

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static ConsegnaStudente;

// 20 — PINATO EDDY — Traccia B — Esercizio 2
// Adattamento: classe contenitore e modificatori public static.
// Fonte: exams/consegne/b/Pinato_eddy_exam_2.cs
// Intervento (−5): usato il parametro startFloor, confronti con == e ritorno di Energy.
public static class ConsegnaStudente
{
    public static int CalculateElevatorEnergy(int startFloor, List<int> requestedFloors)
    {
        int Energy = 0;
        foreach(int f in requestedFloors)
        {
            if(startFloor == 4)
            {
                Energy = (3*3) + 2;
            }else if(startFloor == 2)
            {
                Energy = (2*1) + 2;
            }else if(startFloor == 5 )
            {
                Energy = (3*3) + 2;
            }
        }
        return Energy;
    }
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
// Fonte: exams/consegne/b/Pinato_eddy_exam_2.cs
int CalculateElevatorEnergy(int startFloor, List<int> requestedFloors)
{
    int startFloor = 1;
    int Energy = 0;
    foreach(int f in requestedFloors)
    {
        if(startFloor = 4)
        {
            Energy = (3*3) + 2;
        }else if(startFloor = 2)
        {
            Energy = (2*1) + 2;
        }else if(startFloor = 5 )
        {
            Energy = (3*3) + 2;
        }
    }
    return startFloor;
}
#endif
