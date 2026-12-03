/*
Esercizio 1 (25 Punti) — Stagionatura Formaggi

Scrivi la funzione:
List<string> ClassifyCheeseBatches(List<(int AgingMonths, double HumidityPercent, bool HasDefects)> batches)

La funzione riceve una lista di lotti di formaggio di un caseificio e restituisce una nuova lista con la categoria assegnata 
a ciascun lotto, nello stesso ordine, applicando le seguenti regole in ordine di priorità:

    Se AgingMonths < 0 oppure HumidityPercent < 0 oppure HumidityPercent > 100 → "INVALID".
    Se HasDefects == true → "REJECTED".
    Se AgingMonths >= 24 e HumidityPercent è compresa tra 75.0 e 85.0 (inclusi) → "RISERVA".
    Se AgingMonths >= 12 → "STAGIONATO".
    In tutti gli altri casi → "FRESCO".

Esempio:
Input:  [(30, 80.0, false), (18, 70.0, false), (6, 82.0, false), (28, 80.0, true), (-2, 80.0, false)]
Output: ["RISERVA", "STAGIONATO", "FRESCO", "REJECTED", "INVALID"]
*/

/*
PROVA DI INPUT/OUTPUT
List<(int, double, bool)> input = [(30, 80.0, false), (18, 70.0, false), (6, 82.0, false), (28, 80.0, true), (-2, 80.0, false)];
Console.WriteLine(String.Join("\n", ClassifyCheeseBatches(input)));
*/

List<string> ClassifyCheeseBatches(List<(int AgingMonths, double HumidityPercent, bool HasDefects)> batches)
{
    return batches
        .Select(batch =>                                                                                                    //per ogni batch
        {
            if(batch.AgingMonths < 0 || batch.HumidityPercent > 100) return "INVALID";                                      //verifico regola 1
            if(batch.HasDefects) return "REJECTED";                                                                         //verifico regola 2
            if(batch.AgingMonths >=24 && 75.0 <= batch.HumidityPercent && batch.HumidityPercent <= 85.0)  return "RISERVA"; //verifico regola 3
            if(batch.AgingMonths >= 12) return "STAGIONATO";                                                                //verifico regola 4
            return "FRESCO";                                                                                                //tutti gli altri casi
        })
        .ToList();                                                                                                          //converto in list.
}