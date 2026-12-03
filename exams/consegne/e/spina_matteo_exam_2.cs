// spina_matteo_exam_2.cs

// Dictionary<int, int> ComputeMinimalChange(int amountCents)

// Un distributore automatico di caffè deve erogare un resto pari ad amountCents
//  centesimi usando il minor numero possibile di monete. I tagli di monete 
// disponibili (in centesimi) sono: 200, 100, 50, 20, 10, 5, 2, 1 (in quantità illimitata).

// La funzione restituisce un dizionario dove la chiave è il taglio della moneta
//  e il valore è il numero di monete erogate di quel taglio.
// Nel dizionario devono comparire solo i tagli effettivamente utilizzati (quantità > 0).
// Se amountCents <= 0, restituisce un dizionario vuoto.


// Esempio:
// Input:  287
// Output: { 200: 1, 50: 1, 20: 1, 10: 1, 5: 1, 2: 1 }


Dictionary<int, int> ComputeMinimalChange(int amountCents)
{
    if (amountCents <= 0) return new Dictionary<int, int> { };

    List<int> coinsValues = [200, 100, 50, 20, 10, 5, 2, 1];
    Dictionary<int, int> result = new();

    coinsValues.Aggregate(amountCents, (remainingCents, coinValue) =>
    {
        int numberOfCoins = remainingCents / coinValue;
        if (numberOfCoins > 0) { result.TryAdd(coinValue, numberOfCoins); }
        return remainingCents % coinValue;
    });

    return result;
}

List<int> inputs = [287, 100, 0, 13];
var outputs = inputs.Select(input => ComputeMinimalChange(input)).ToList();
foreach (var output in outputs)
{
    Console.WriteLine("----");

    foreach (var (k, v) in output)
    {
        Console.WriteLine($"{k}: {v}");
    }
}
// output= { 200: 1, 50: 1, 20: 1, 10: 1, 5: 1, 2: 1 };