#:sdk MSTest.Sdk@4.5.2

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static ConsegnaStudente;

// 23 — SPINA MATTEO — Traccia E — Esercizio 3
// Adattamento: classe contenitore e modificatori public static.
// Codice della consegna e test della traccia E.
// Fonte: exams/consegne/e/spina_matteo_exam_3.cs
public static class ConsegnaStudente
{
    public static Dictionary<string, double> CalculateGateRevenues(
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
}

[TestClass]
public class Esercizio3Tests
{
    [TestMethod]
    public void GateRevenues_MatchExample()
    {
        var result = CalculateGateRevenues([(" nord ", "Standard", 50.0, false), ("Sud", "VIP", 100.0, true),
             ("Nord", "vip", 50.0, false), ("Est", "Standard", 40.0, false), ("EST", "Standard", -10.0, false)]);

        Assert.AreEqual(2, result.Count);
        Assert.AreEqual(110.0, result["NORD"], 0.000001);
        Assert.AreEqual(40.0, result["EST"], 0.000001);
    }

    [TestMethod]
    public void GateRevenues_NormalizeGatesAndApplyVipSurchargeIgnoringCase()
    {
        var result = CalculateGateRevenues([(" nord est ", "vIp", 2.25, false), ("NORD EST", "Guest", 0.99, false),
             ("Nord est", "VIP", 0.10, false), (" Sud ", "VIPER", 2.0, false)]);

        Assert.AreEqual(2, result.Count);
        Assert.AreEqual(3.81, result["NORD EST"], 0.000001);
        Assert.AreEqual(2.0, result["SUD"], 0.000001);
    }

    [TestMethod]
    public void GateRevenues_IgnoreInvalidTicketsEvenAtAnExistingGate()
    {
        var result = CalculateGateRevenues([("Nord", "VIP", 4.0, false), (" nord ", "VIP", 2.0, true),
             ("Nord", "Standard", -1.0, false), ("Est", "VIP", 0.0, false)]);

        Assert.AreEqual(1, result.Count);
        Assert.AreEqual(4.8, result["NORD"], 0.000001);
    }

    [TestMethod]
    public void GateRevenues_OmitAllGatesWithoutValidTickets()
    {
        Assert.AreEqual(0, CalculateGateRevenues([("Nord", "VIP", 3.0, true), ("Est", "VIP", 0.0, false), ("Sud", "Standard", -1.0, false)]).Count);
    }

    [TestMethod]
    public void GateRevenues_ReturnEmptyForNoTickets()
    {
        Assert.AreEqual(0, CalculateGateRevenues([]).Count);
    }
}

#if false // Sorgente originale integrale, escluso dalla compilazione dei test.
// Fonte: exams/consegne/e/spina_matteo_exam_3.cs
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
#endif
