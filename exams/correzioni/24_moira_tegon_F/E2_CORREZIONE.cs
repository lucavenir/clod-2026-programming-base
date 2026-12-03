#:sdk MSTest.Sdk@4.5.2

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static ConsegnaStudente;

// 24 — TEGON MOIRA — Traccia F — Esercizio 2
// Adattamento: classe contenitore e modificatori public static.
// Fonte: exams/consegne/f/tegon_moira_exam_2.cs
public static class ConsegnaStudente
{
    public static int SimulateWaterTank(int capacityLiters, int initialLiters, List<int> dailyChanges)
    {
        if(dailyChanges.Count <= 0) return 0;

        int currentLevel = initialLiters;
        int waste = 0;
        foreach(var change in dailyChanges)
        {
            currentLevel += change;
            if (currentLevel > capacityLiters)
            {
                waste += currentLevel - capacityLiters;
                currentLevel = capacityLiters;
            }
            if(currentLevel < 0) currentLevel = 0;
        }

        return waste;
    }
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

#if false // Sorgente originale integrale, escluso dalla compilazione dei test.
// Fonte: exams/consegne/f/tegon_moira_exam_2.cs
/*** ASSUNZIONI
 - capacityLiters non è mai nullo o negativo
*/

/*** SCELTA IMPLEMENTATIVA
 - per correttezza semantica ho preferito creare una nuova variabile currentLevels,
   anziché utilizzare initialLiters.
*/

// TEST
// empty list:                0  OK
Console.WriteLine(SimulateWaterTank(100, 60, []));                 
// non-empty list:           20  OK
Console.WriteLine(SimulateWaterTank(100, 60, [50, -30, 40, -90, 20]));
// massive leak in the tank:  0  OK
Console.WriteLine(SimulateWaterTank(100, 60, [-200]));
// super rainy day:         260  OK
Console.WriteLine(SimulateWaterTank(100, 60, [300]));



// IMPLEMENTATION
int SimulateWaterTank(int capacityLiters, int initialLiters, List<int> dailyChanges)
{
    if(dailyChanges.Count <= 0) return 0;

    int currentLevel = initialLiters;
    int waste = 0;
    foreach(var change in dailyChanges)
    {
        currentLevel += change;
        if (currentLevel > capacityLiters)
        {
            waste += currentLevel - capacityLiters;
            currentLevel = capacityLiters;
        }
        if(currentLevel < 0) currentLevel = 0;
    }

    return waste;
}
#endif
