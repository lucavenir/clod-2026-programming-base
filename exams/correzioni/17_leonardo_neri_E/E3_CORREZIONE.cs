#:sdk MSTest.Sdk@4.5.2

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static ConsegnaStudente;

// 17 — NERI LEONARDO — Traccia E — Esercizio 3
// Adattamento: classe contenitore e modificatori public static.
// Codice della consegna e test della traccia E.
// Fonte: exams/consegne/e/Neri_Leonardo_exam_3.cs
public static class ConsegnaStudente
{
    public static Dictionary<string, double> CalculateGateRevenues(List<(
        string Gate, 
        string TicketCategory, 
        double BasePrice, 
        bool IsCancelled)
        > tickets){

        List<(string Gate, double BasePrice)> filteredTickets = tickets
            .Where(x => !x.IsCancelled)
            .Where(x => x.BasePrice > 0)
            .Select(x=> {
                if(x.TicketCategory.Trim().ToUpper() == "VIP"){
                    x.BasePrice *= 1.2;
                }
                return (x.Gate.Trim().ToUpper(), x.BasePrice);})
            .ToList();

        Dictionary<string, double> result = [];
        foreach(var (Gate, BasePrice) in filteredTickets){
            if (!result.ContainsKey(Gate)){
                result[Gate] = BasePrice;
            }else{
                result[Gate] += BasePrice;
            }
        }
        return result;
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
// Fonte: exams/consegne/e/Neri_Leonardo_exam_3.cs
// List<(string,string,double,bool)> input = [(" nord ", "Standard", 50.0, false), ("Sud", "VIP", 100.0, true), ("Nord", "vip", 50.0, false), ("Est", "Standard", 40.0, false), ("EST", "Standard", -10.0, false), ("OVEST", "Standard", 123.0, false)];
// Dictionary<string, double> results = CalculateGateRevenues(input);

// foreach(var res in results){
//     Console.WriteLine("["+res.Key+", "+res.Value+"]");
// }




Dictionary<string, double> CalculateGateRevenues(List<(
    string Gate, 
    string TicketCategory, 
    double BasePrice, 
    bool IsCancelled)
    > tickets){

    List<(string Gate, double BasePrice)> filteredTickets = tickets
        .Where(x => !x.IsCancelled)
        .Where(x => x.BasePrice > 0)
        .Select(x=> {
            if(x.TicketCategory.Trim().ToUpper() == "VIP"){
                x.BasePrice *= 1.2;
            }
            return (x.Gate.Trim().ToUpper(), x.BasePrice);})
        .ToList();

    Dictionary<string, double> result = [];
    foreach(var (Gate, BasePrice) in filteredTickets){
        if (!result.ContainsKey(Gate)){
            result[Gate] = BasePrice;
        }else{
            result[Gate] += BasePrice;
        }
    }
    return result;
}
#endif
