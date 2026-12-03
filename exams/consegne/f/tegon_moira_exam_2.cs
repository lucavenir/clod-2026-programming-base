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
