/*** ASSUNZIONI
 - il dizionario di input contiene stringhe sempre valide per le chiavi (non nulle, da non normalizzare, non vuote)
 - le copie attuali sono sempre un numero >= 0
*/

/*** SCELTA IMPLEMENTATIVA
 - so che in C# è idiomatico TryGetValue per accedere ai dizionari, ma ho preferito utilizzare ContainsKey
   perché il valore della chiave andrebbe comunque a sovrascriversi se il dizionario di input contenesse doppioni.
   Se la chiave avesse avuto per valore una collezione, ad esempio una lista, allora avrei utilizzato
   TryGetValue per aggiungere il nuovo valore alla collezione.
*/


// TEST
Dictionary<string, (int CurrentCopies, int MaxCopies)> inventory = [];
inventory["Il Nome della Rosa"] = (4, 21);
inventory["Dune"] = (15, 20);
inventory["1984"] = (5, 20);
inventory["Guida Galattica"] = (0, 10);
inventory["Dark Knight"] = (2,3);        // copie attuali <= 25%
inventory["Ocean's 11"] = (2,0);         // max copie < 1

// non-empty dictionary: OK
Dictionary<string, double> test = FindLowStockBooks(inventory);
foreach(var (Key,Value) in test) Console.WriteLine($"{Key} : {Value}");


// IMPLEMENTATION
Dictionary<string, double> FindLowStockBooks(Dictionary<string, (int CurrentCopies, int MaxCopies)> inventory)
{
    Dictionary<string, double> result = [];
    foreach(var (Key,Value) in inventory)
    {
        if(Value.CurrentCopies <= (Value.MaxCopies * 0.25) && Value.MaxCopies > 0)
        {
            if(!result.ContainsKey(Key)) result[Key] = 0.0;
            // Ricordati che mi ignora il .0, ma è davvero un double :) <3
            result[Key] = (100.0 * Value.CurrentCopies) / Value.MaxCopies;
        }
    }
    
    return result;
}