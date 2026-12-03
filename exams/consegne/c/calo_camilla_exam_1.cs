/*La funzione riceve una lista di ordini di una pasticceria e restituisce una nuova lista con il costo di consegna in Euro per ciascun ordine, 
nello stesso ordine, secondo queste regole:
Se OrderAmount < 0 oppure DistanceKm < 0 → il costo è -1.0 (ordine non valido).
Se OrderAmount >= 50 → costo base 0.00€ (consegna standard gratuita).
Altrimenti, il costo base dipende dalla distanza:
DistanceKm <= 5 → 3.00€.
DistanceKm <= 15 (e > 5) → 6.00€.
DistanceKm > 15 → 10.00€.
Se l'ordine è valido e IsExpress == true, si aggiunge un supplemento fisso di 4.00€ (anche quando il costo base è gratuito).
Esempio:
Input:  [(60, 10, false), (30, 4, false), (25, 12, true), (55, 20, true), (-5, 3, false)]
Output: [0.0, 3.0, 10.0, 4.0, -1.0]
*/

List<(int, int, bool)> orders = [(60, 10, false), (30, 4, false), (25, 12, true), (55, 20, true), (-5, 3, false)];

Console.WriteLine(String.Join("\n", CalculateBakeryShippingCosts(orders)));



List<double> CalculateBakeryShippingCosts(List<(int OrderAmount, int DistanceKm, bool IsExpress)> orders)
{
    List<double> result = [];
    foreach (var (OrderAmount, DistanceKm, IsExpress) in orders)
    {
        if (OrderAmount < 0 || DistanceKm < 0)
        {
            result.Add(- 1.00);
        }
        else if (OrderAmount > 50)
        {
            result.Add(0.00);
        }
        else if (DistanceKm <= 5)
        {
            result.Add(3.00);
        }
        else if (DistanceKm > 5 && DistanceKm <= 15)
        {
            result.Add(6.00);
        }
        else if (DistanceKm > 15)
        {
            result.Add(10.00);
        }
    }
    return result;
}

//non so come aggiungere +4 ad ogni elemento se IsExpress true :(
