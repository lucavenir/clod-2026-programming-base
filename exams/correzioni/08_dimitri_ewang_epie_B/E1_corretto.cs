#:sdk MSTest.Sdk@4.5.2

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static ConsegnaStudente;

// 08 — EPIE DIMITRI EWANG — Traccia B — Esercizio 1
// Adattamento: classe contenitore e modificatori public static.
// Fonte: exams/consegne/b/epie_dimitri_exam_1.cs
// Intervento (−2) — Gli sconti riguardano solo le soste valide.
// Intervento (−2) — Lo sconto residente del 25% lascia da pagare il 75%.
public static class ConsegnaStudente
{
    public static List<double> CalculateParkingFees(List<(int Hours, bool IsResident, bool IsElectric)> stays)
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

                if(Hours >= 0 && IsElectric)
                    costs[position] *= 0.5;
              
                if(Hours >= 0 && !IsElectric && IsResident)
                    costs[position] *= 0.75;

                position++;
              
                
        }

        return costs;
    }
}

[TestClass]
public class Esercizio1Tests
{
    [TestMethod]
    public void ParkingFees_MatchExample()
    {
        var result = CalculateParkingFees([(1, false, false), (4, true, false), (12, false, true), (-2, false, false)]);
        CollectionAssert.AreEqual(new double[] { 2.0, 5.25, 7.5, -1.0 }, result);
    }

    [TestMethod]
    public void ParkingFees_UseFirstAndAdditionalHourRates()
    {
        var result = CalculateParkingFees([(0, true, true), (1, false, false), (2, false, false), (3, false, false)]);
        CollectionAssert.AreEqual(new double[] { 0.0, 2.0, 4.0, 5.5 }, result);
    }

    [TestMethod]
    public void ParkingFees_CapBaseFeeBeforeDiscounts()
    {
        var result = CalculateParkingFees([(9, false, false), (10, false, false), (10, true, false), (24, false, true)]);
        CollectionAssert.AreEqual(new double[] { 14.5, 15.0, 11.25, 7.5 }, result);
    }

    [TestMethod]
    public void ParkingFees_GiveElectricDiscountPriorityOverResidentDiscount()
    {
        var result = CalculateParkingFees([(3, true, true), (3, false, true), (3, true, false)]);
        CollectionAssert.AreEqual(new double[] { 2.75, 2.75, 4.125 }, result);
    }

    [TestMethod]
    public void ParkingFees_KeepInvalidFeeWithDiscountFlags()
    {
        var result = CalculateParkingFees([(-1, true, true)]);
        CollectionAssert.AreEqual(new double[] { -1.0 }, result);
    }

    [TestMethod]
    public void ParkingFees_ReturnEmptyForNoStays()
    {
        Assert.AreEqual(0, CalculateParkingFees([]).Count);
    }

}

#if false // Sorgente originale integrale, escluso dalla compilazione dei test.
// Fonte: exams/consegne/b/epie_dimitri_exam_1.cs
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
#endif
