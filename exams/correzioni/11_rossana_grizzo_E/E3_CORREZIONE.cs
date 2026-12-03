#:sdk MSTest.Sdk@4.5.2

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static ConsegnaStudente;

// 11 — GRIZZO ROSSANA — Traccia E — Esercizio 3
// Adattamento: classe contenitore e modificatori public static.
// Codice della consegna e test della traccia E.
// Fonte: exams/consegne/e/grizzo_rossana_exam_3.cs
public static class ConsegnaStudente
{
    public static Dictionary<string, double> CalculateGateRevenues(List<(string Gate, string TicketCategory, double BasePrice, bool IsCancelled)> tickets)
    {   //filtro tenendo solo i validi e rimappo facendo le trasformazioni necessarie
        //...faccio trim e to upper anche su category per evitare problemi se utente passa con formato sbagliato 
        List<(string Gate, string TicketCategory, double BasePrice)> filtered=tickets.Where(x=>!x.IsCancelled)
                                                                                                       .Where(x => x.BasePrice > 0)
                                                                                                       .Select(x => 
                                                                                                       (
                                                                                                        Gate:x.Gate.Trim().ToUpper(),
                                                                                                        TicketCategory:x.TicketCategory.Trim().ToUpper(),
                                                                                                        x.BasePrice)).ToList();
        return filtered.GroupBy(x=>x.Gate)
                       .ToDictionary(x=>x.Key,x=>x.Sum(x=>x.TicketCategory=="VIP"?x.BasePrice*1.20:x.BasePrice));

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
// Fonte: exams/consegne/e/grizzo_rossana_exam_3.cs


Dictionary<string, double> res=CalculateGateRevenues([(" nord ", "Standard", 50.0, false), ("Sud", "VIP", 100.0, true), ("Nord", "vip", 50.0, false), ("Est", "Standard", 40.0, false), ("EST", "Standard", -10.0, false)]);
foreach(var entry in res)
{
    Console.WriteLine(entry.Key +": "+entry.Value);
}



Dictionary<string, double> CalculateGateRevenues(List<(string Gate, string TicketCategory, double BasePrice, bool IsCancelled)> tickets)
{   //filtro tenendo solo i validi e rimappo facendo le trasformazioni necessarie
    //...faccio trim e to upper anche su category per evitare problemi se utente passa con formato sbagliato 
    List<(string Gate, string TicketCategory, double BasePrice)> filtered=tickets.Where(x=>!x.IsCancelled)
                                                                                                   .Where(x => x.BasePrice > 0)
                                                                                                   .Select(x => 
                                                                                                   (
                                                                                                    Gate:x.Gate.Trim().ToUpper(),
                                                                                                    TicketCategory:x.TicketCategory.Trim().ToUpper(),
                                                                                                    x.BasePrice)).ToList();
    return filtered.GroupBy(x=>x.Gate)
                   .ToDictionary(x=>x.Key,x=>x.Sum(x=>x.TicketCategory=="VIP"?x.BasePrice*1.20:x.BasePrice));

}
#endif
