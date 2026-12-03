/*
   Esercizio 1 (25 Punti) — Tariffa Parcheggio
Scrivi la funzione:
List<double> CalculateParkingFees(List<(int Hours, bool IsResident, bool IsElectric)> stays)
La funzione riceve una lista di soste in un parcheggio comunale e restituisce una nuova lista con il costo in Euro
per ciascuna sosta, nello stesso ordine, secondo queste regole:

Se Hours < 0 → il costo è -1.0 (che significa “dato non valido”).
Se Hours == 0 → il costo è 0.0.
Prime 2 ore: 2.00€/ora.

Oltre le 2 ore: le prime 2 ore costano 4.00€ complessivi, più 1.50€ per ogni ora successiva.
Tetto massimo giornaliero: il costo base (prima degli sconti) non supera mai 15.00€.
Sconti (non cumulabili, su soste valide): se IsElectric == true si applica uno sconto del 50%; altrimenti,
se IsResident == true, si applica uno sconto del 25%.

Esempio:
Input:  [(1, false, false), (4, true, false), (12, false, true), (-2, false, false)]
Output: [2.0, 5.25, 7.5, -1.0]


*/

List<double> CalculateParkingFees(List<(int Hours, bool IsResident, bool IsElectric)> stays)
{   
    int position = 0;
    List<double> costs = [];
    foreach(var (Hours, IsResident, IsElectric) in stays) {

            if(Hours < 0) 
            costs.Add(-1.0);
            
            if (Hours == 0)
            costs.Add(0.0);

            if (Hours <= 2 && Hours > 0)
            costs.Add(2.0*Hours);

            if(Hours > 2)
            costs.Add(4.0 + (1.5*(Hours-2)));
        
            if(costs[position] > 15.0)
                costs[position] = 15.0;

            if(IsElectric)
                costs[position] *= 0.5;
          
            if(!IsElectric && IsResident)
                costs[position] *= 0.25;

            position++;
          
            
    }

    return costs;
}