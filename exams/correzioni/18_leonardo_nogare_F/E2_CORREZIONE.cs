#:sdk MSTest.Sdk@4.5.2

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static ConsegnaStudente;

// 18 — NOGARÈ LEONARDO — Traccia F — Esercizio 2
// Adattamento: classe contenitore e modificatori public static.
// Fonte: exams/consegne/f/nogarè_leonardo_exam_2.cs
public static class ConsegnaStudente
{
    public static int SimulateWaterTank(int capacityLiters, int initialLiters, List<int> dailyChanges)
    {
        int WaterWasted = 0;                                    //inizializzo variabile di ritorno a 0
        int ActualWater = initialLiters;                        //creo variabile tenere nota della quantità disponibile e la inizializzo a initialLiters
        if (dailyChanges.Count == 0) return 0;                  //se la lista di variazioni giornaliere è vuota (non ho storico) ritorno 0
        foreach(int variation in dailyChanges)                  //per ogni variazione nella lista di input
        {
            ActualWater += variation;                           //sommo la variazione alla quantità presente
            if (ActualWater > capacityLiters)                   //se quantità presente supera la capacità massima
            {
                WaterWasted += ActualWater - capacityLiters;    //straborda, quindi sommo quello che fuoriesce alla quantità di acqua sprecata fino a quel punto
                ActualWater = capacityLiters;                   //e la quantità di acqua quindi la fisso alla massima capacità del serbatoio
            }
            if (ActualWater < 0) ActualWater = 0;               //se invece la quantità di acqua diventa negativa la setto a 0 (immagino che per quel giorno sia stata usata un altra fonte...)
        }
        return WaterWasted;                                     //ritorno al chiamante il numero di litri sprecati.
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
// Fonte: exams/consegne/f/nogarè_leonardo_exam_2.cs
/*
Esercizio 2 (40 Punti) — Serbatoio dell'Orto

Scrivi la funzione:
int SimulateWaterTank(int capacityLiters, int initialLiters, List<int> dailyChanges)

Un serbatoio per l'irrigazione dell'orto ha una capacità massima di capacityLiters litri e parte con 
initialLiters litri d'acqua (assumi 0 <= initialLiters <= capacityLiters). 
Ogni giorno subisce una variazione indicata in dailyChanges (positiva per pioggia, negativa per irrigazione):
Ad ogni giorno si somma la variazione al livello corrente del serbatoio.

Se il livello supera capacityLiters, l'acqua in eccesso trabocca e viene sprecata, mentre il livello del serbatoio si ferma a capacityLiters.
Se il livello scende sotto 0, il serbatoio si svuota completamente e il livello resta a 0.

La funzione deve restituire il totale complessivo di litri sprecati per traboccamento al termine della simulazione. 
Se dailyChanges è vuota, restituisce 0.

Esempio:
Input:  capacityLiters = 100, initialLiters = 60, dailyChanges = [50, -30, 40, -90, 20]
// G1: 60+50=110 (livello 100, spreco 10) | G2: 70 | G3: 70+40=110 (livello 100, spreco 10) | G4: 10 | G5: 30
Output: 20
*/

/*
PROVA DI INPUT/OUTPUT
int capacityLiters = 100;
int initialLiters = 60;
List<int> dailyChanges = [50, -30, 40, -90, 20];
Console.WriteLine(SimulateWaterTank(capacityLiters, initialLiters, dailyChanges));
*/

int SimulateWaterTank(int capacityLiters, int initialLiters, List<int> dailyChanges)
{
    int WaterWasted = 0;                                    //inizializzo variabile di ritorno a 0
    int ActualWater = initialLiters;                        //creo variabile tenere nota della quantità disponibile e la inizializzo a initialLiters
    if (dailyChanges.Count == 0) return 0;                  //se la lista di variazioni giornaliere è vuota (non ho storico) ritorno 0
    foreach(int variation in dailyChanges)                  //per ogni variazione nella lista di input
    {
        ActualWater += variation;                           //sommo la variazione alla quantità presente
        if (ActualWater > capacityLiters)                   //se quantità presente supera la capacità massima
        {
            WaterWasted += ActualWater - capacityLiters;    //straborda, quindi sommo quello che fuoriesce alla quantità di acqua sprecata fino a quel punto
            ActualWater = capacityLiters;                   //e la quantità di acqua quindi la fisso alla massima capacità del serbatoio
        }
        if (ActualWater < 0) ActualWater = 0;               //se invece la quantità di acqua diventa negativa la setto a 0 (immagino che per quel giorno sia stata usata un altra fonte...)
    }
    return WaterWasted;                                     //ritorno al chiamante il numero di litri sprecati.
}
#endif
