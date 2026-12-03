#:sdk MSTest.Sdk@4.5.2

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static ConsegnaStudente;

// 14 — MASTRO CLAUDIO — Traccia B — Esercizio 2
// Adattamento: classe contenitore e modificatori public static.
// Fonte: exams/consegne/b/mastro_claudio_exam_2.cs
public static class ConsegnaStudente
{
    public static int CalculateElevatorEnergy(int startFloor, List<int> requestedFloors)
    {
        int energyUsed = 0;

        if (requestedFloors.Count == 0)
            return 0;

        foreach (var floor in requestedFloors)
        {
            if (startFloor == floor)
                energyUsed += 0;
            
            else if (startFloor < floor)
            {
                energyUsed += 2;
                for (int i = startFloor+1; i<=floor; i++)
                {
                    energyUsed += 3;
                }
            }

            else if (startFloor > floor)
            {
                energyUsed += 2;
                for (int i = startFloor-1; i>=floor; i--)
                {
                    energyUsed += 1;
                }
            }

            startFloor = floor;
        }

        return energyUsed;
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
// Fonte: exams/consegne/b/mastro_claudio_exam_2.cs
int CalculateElevatorEnergy(int startFloor, List<int> requestedFloors)
{
    int energyUsed = 0;

    if (requestedFloors.Count == 0)
        return 0;

    foreach (var floor in requestedFloors)
    {
        if (startFloor == floor)
            energyUsed += 0;
        
        else if (startFloor < floor)
        {
            energyUsed += 2;
            for (int i = startFloor+1; i<=floor; i++)
            {
                energyUsed += 3;
            }
        }

        else if (startFloor > floor)
        {
            energyUsed += 2;
            for (int i = startFloor-1; i>=floor; i--)
            {
                energyUsed += 1;
            }
        }

        startFloor = floor;
    }

    return energyUsed;
}
#endif
