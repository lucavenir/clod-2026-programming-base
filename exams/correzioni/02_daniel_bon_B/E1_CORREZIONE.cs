#:sdk MSTest.Sdk@4.5.2

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static ConsegnaStudente;

// 02 — BON DANIEL — Traccia B — Esercizio 1
// Adattamento: classe contenitore e modificatori public static.
// Fonte: exams/consegne/b/Bon_Daniel_exam_1.cs
public static class ConsegnaStudente
{
    public static List<double> CalculateParkingFees(List<(int Hours, bool IsResident, bool IsElectric)> stays){
        
        List <double> output =[];
        double discount =0;
            foreach(var (Hours, IsResident, IsElectric) in stays)
        {
            if(Hours<0 || Hours==0)
                output.Add(Hours<0 ? -1.0 : 0.0);
            else
            {
                if(IsResident)
                    discount=0.25;
                if(IsElectric)
                    discount=0.5;
                if(Hours<=2)
                    output.Add(Hours*2*(1-discount));
                else output.Add((4+(Hours-2)*1.5)<15 ? (4+(Hours-2)*1.5)*(1-discount) : 15.0*(1-discount));
            }
            discount=0;
        }

        return output;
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
// Fonte: exams/consegne/b/Bon_Daniel_exam_1.cs
List <(int, bool,bool)> Input =  [(1, false, false), (4, true, false), (12, false, true), (-2, false, false)];

Console.WriteLine(string.Join("\n",CalculateParkingFees(Input)));

List<double> CalculateParkingFees(List<(int Hours, bool IsResident, bool IsElectric)> stays){
    
    List <double> output =[];
    double discount =0;
        foreach(var (Hours, IsResident, IsElectric) in stays)
    {
        if(Hours<0 || Hours==0)
            output.Add(Hours<0 ? -1.0 : 0.0);
        else
        {
            if(IsResident)
                discount=0.25;
            if(IsElectric)
                discount=0.5;
            if(Hours<=2)
                output.Add(Hours*2*(1-discount));
            else output.Add((4+(Hours-2)*1.5)<15 ? (4+(Hours-2)*1.5)*(1-discount) : 15.0*(1-discount));
        }
        discount=0;
    }

    return output;
}
#endif
