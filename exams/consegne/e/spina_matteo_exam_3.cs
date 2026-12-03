// spina_matteo_exam_3.cs

// Dictionary<string, double> CalculateGateRevenues(
// List<(string Gate, string TicketCategory, double BasePrice, bool IsCancelled)> tickets)

// Dato l'elenco dei biglietti registrati ai varchi di un concerto, calcola e
//  restituisce un dizionario che associa a ciascun varco (Gate) l'incasso totale raccolto:

// I biglietti con IsCancelled == true oppure BasePrice <= 0 devono essere ignorati.

// Il nome del varco (Gate) va pulito dagli spazi iniziali/finali (.Trim()) e 
// convertito interamente in MAIUSCOLO (es. " nord " e "Nord" vanno sommati sotto "NORD").

// Sul prezzo effettivo di ciascun biglietto valido si applica una maggiorazione
// in base a TicketCategory (ignorando maiuscole/minuscole):

// Se TicketCategory è "VIP" → il prezzo effettivo è BasePrice * 1.20 (+20% diritti prevendita);

// In tutti gli altri casi → il prezzo effettivo è BasePrice.

// I varchi senza alcun biglietto valido non devono comparire nel dizionario restituito.

// Esempio:
// Input:  [(" nord ", "Standard", 50.0, false), ("Sud", "VIP", 100.0, true), ("Nord", "vip", 50.0, false), ("Est", "Standard", 40.0, false), ("EST", "Standard", -10.0, false)]
// Output: { "NORD": 110.0, "EST": 40.0 }

Dictionary<string, double> CalculateGateRevenues(
    List<(string Gate, string TicketCategory, double BasePrice, bool IsCancelled)> tickets)
{
    var validTickets = tickets
        .Where(ticket => !ticket.IsCancelled)
        .Where(ticket => ticket.BasePrice > 0);

    var cleanedTickets = validTickets.Select(ticket => (
        Gate: ticket.Gate.Trim().ToUpper(), TicketCategory: ticket.TicketCategory.Trim().ToUpper(), ticket.BasePrice));

    var recalcPriceTickets = cleanedTickets.Select(ticket =>
    {
        double ActualPrice = ticket.TicketCategory == "VIP" ? ticket.BasePrice * 1.2 : ticket.BasePrice;
        return (ticket.Gate, ticket.TicketCategory, ActualPrice);
    });
    
    var totalByGate = recalcPriceTickets.GroupBy(ticket => ticket.Gate)
    .ToDictionary(g => g.Key, g => g.Sum(ticket => ticket.ActualPrice));

    return totalByGate;
}



List<(string Gate, string TicketCategory, double BasePrice, bool IsCancelled)> input = [
    (" nord ", "Standard", 50.0, false),
    ("Sud", "VIP", 100.0, true),
    ("Nord", "vip", 50.0, false),
    ("Est", "Standard", 40.0, false),
    ("EST", "Standard", -10.0, false),
    ("gigi", "Standard", 0, false),
    ("nani", "Standard", -1, false),
    ];
var output = CalculateGateRevenues(input);
foreach (var (k, v) in output)
{

    Console.WriteLine($"{k}: [{string.Join(",", v)}]");
}