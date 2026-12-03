/*
Esercizio 1 (25 Punti) — Biglietteria del Cinema

La funzione riceve una lista di richieste di biglietti e restituisce 
una nuova lista contenente il prezzo in Euro calcolato per ciascuna richiesta, 
nello stesso ordine, secondo queste regole:

Se Age < 0 → il prezzo è -1.0 (richiesta non valida).
Se Age < 12 → prezzo base 5.00€.
Se Age >= 65 → prezzo base 6.00€.
In tutti gli altri casi (12 <= Age < 65): prezzo base 7.50€ se IsStudent == true, altrimenti 10.00€.
Se la richiesta è valida (Age >= 0) e IsWeekend == true, si aggiunge un supplemento fisso di 1.50€ al prezzo base.
*/

static List<double> CalculateCinemaTicketPrices(List<(int Age, bool IsStudent, bool IsWeekend)> requests)
{
    var ticketPrices = new List<double>();
    foreach (var richiesta in requests)
    {
        int age = richiesta.Age;
        if (age < 0)
        {
            ticketPrices.Add(-1.0);
        }
        double ticketPrice = 0.0;
        if (age < 12)
        {
            ticketPrice = ticketPrice + 5.00;
        }
        else if (age >= 65)
        {
            ticketPrice = ticketPrice + 6.00;
        }
        else
        {
            if (richiesta.IsStudent)
            {
                ticketPrice = ticketPrice + 7.50;
            }
            else 
            {
                ticketPrice = ticketPrice + 10.00;
            }
        }
        if (richiesta.IsWeekend)
        {
            ticketPrice = ticketPrice + 1.50;
        }
        ticketPrices.Add(ticketPrice);
    }
    return ticketPrices;
}    