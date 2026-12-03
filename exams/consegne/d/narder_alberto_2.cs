// Scrivi la funzione:
// int CountRequiredBookBoxes(List<int> bookWeightsGrams, int maxBoxWeightGrams)
// Una libreria deve imballare dei libri in scatole che reggono ciascuna al massimo maxBoxWeightGrams grammi.
// I libri vanno inseriti rigorosamente nell'ordine in cui compaiono nella lista:
// Finché il libro corrente entra nella scatola aperta senza superare maxBoxWeightGrams, lo inserisci nella scatola attuale.
// Se il libro corrente non ci sta, chiudi la scatola attuale, ne apri una nuova e vi inserisci il libro.
// Se maxBoxWeightGrams <= 0 oppure esiste almeno un libro con peso <= 0 o peso > maxBoxWeightGrams, restituisce -1.
// Se bookWeightsGrams è vuota (e maxBoxWeightGrams > 0), restituisce 0.


List<int> bookWeightsGrams = [400, 500, 300, 600, 200], maxBoxWeightGrams = 1000;

int CountRequiredBookBoxes(List<int> bookWeightsGrams, int maxBoxWeightGrams)
{
    if (maxBoxWeightGrams <= 0)
        return -1;

    if (bookWeightsGrams == null)
        return -1;

    if (bookWeightsGrams.Count == 0)
        return 0;

    int boxes = 1;
    int currentBoxWeight = 0;

    foreach (int weight in bookWeightsGrams)
    {
       
        if (weight <= 0 || weight > maxBoxWeightGrams)
            return -1;

        
        if (currentBoxWeight + weight > maxBoxWeightGrams)
        {
            boxes++;
            currentBoxWeight = 0;
        }

        
        currentBoxWeight += weight;
    }

    return boxes;
}