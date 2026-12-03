#:sdk MSTest.Sdk@4.5.2

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static ConsegnaStudente;

// 11 — GRIZZO ROSSANA — Traccia E — Esercizio 2
// Adattamento: classe contenitore e modificatori public static.
// Codice della consegna e test della traccia E.
// Fonte: exams/consegne/e/grizzo_rossana_exam_2.cs
public static class ConsegnaStudente
{
    public static Dictionary<int, int> ComputeMinimalChange(int amountCents)
    {   List<int> cents=[200, 100, 50, 20, 10, 5, 2, 1];
        Dictionary<int,int> result=[];
        if (amountCents <= 0)
        {
            return result;
        }
        //all'inizio numero è il parametro
        int num=amountCents;
        for(int i=0; i < cents.Count; i++)
        {   //se posso dividere con numero primo elemento della lista
            if (num / cents[i] > 0)
            {
                result[cents[i]]=num/cents[i];
            } 
            //metto come numero il resto della divisione(le cifre che rimangono) 
            num%=cents[i];
        } 
        return result;
    }
}

[TestClass]
public class Esercizio2Tests
{
    [TestMethod]
    public void MinimalChange_MatchesExample()
    {
        var result = ComputeMinimalChange(287);

        Assert.AreEqual(6, result.Count);
        Assert.AreEqual(1, result[200]);
        Assert.AreEqual(1, result[50]);
        Assert.AreEqual(1, result[20]);
        Assert.AreEqual(1, result[10]);
        Assert.AreEqual(1, result[5]);
        Assert.AreEqual(1, result[2]);
    }

    [TestMethod]
    public void MinimalChange_UsesOnlyTheNeededDenominationForExactMultiple()
    {
        var result = ComputeMinimalChange(600);

        Assert.AreEqual(1, result.Count);
        Assert.AreEqual(3, result[200]);
    }

    [TestMethod]
    public void MinimalChange_UsesOneCentForOddRemainder()
    {
        var result = ComputeMinimalChange(3);

        Assert.AreEqual(2, result.Count);
        Assert.AreEqual(1, result[2]);
        Assert.AreEqual(1, result[1]);
    }

    [TestMethod]
    public void MinimalChange_UsesOneHundredAndMultipleSmallerCoins()
    {
        var result = ComputeMinimalChange(199);

        Assert.AreEqual(5, result.Count);
        Assert.AreEqual(1, result[100]);
        Assert.AreEqual(1, result[50]);
        Assert.AreEqual(2, result[20]);
        Assert.AreEqual(1, result[5]);
        Assert.AreEqual(2, result[2]);
    }

    [TestMethod]
    public void MinimalChange_UsesOneCoinForExactDenomination()
    {
        var result = ComputeMinimalChange(50);

        Assert.AreEqual(1, result.Count);
        Assert.AreEqual(1, result[50]);
    }

    [TestMethod]
    public void MinimalChange_ReturnsEmptyForZero()
    {
        Assert.AreEqual(0, ComputeMinimalChange(0).Count);
    }

    [TestMethod]
    public void MinimalChange_ReturnsEmptyForNegativeAmount()
    {
        Assert.AreEqual(0, ComputeMinimalChange(-1).Count);
    }

}

#if false // Sorgente originale integrale, escluso dalla compilazione dei test.
// Fonte: exams/consegne/e/grizzo_rossana_exam_2.cs

Dictionary<int,int> res= ComputeMinimalChange(287);
foreach(var entry in res)
 {
 Console.WriteLine(entry.Key);
 Console.WriteLine(entry.Value);   
}


Dictionary<int, int> ComputeMinimalChange(int amountCents)
{   List<int> cents=[200, 100, 50, 20, 10, 5, 2, 1];
    Dictionary<int,int> result=[];
    if (amountCents <= 0)
    {
        return result;
    }
    //all'inizio numero è il parametro
    int num=amountCents;
    for(int i=0; i < cents.Count; i++)
    {   //se posso dividere con numero primo elemento della lista
        if (num / cents[i] > 0)
        {
            result[cents[i]]=num/cents[i];
        } 
        //metto come numero il resto della divisione(le cifre che rimangono) 
        num%=cents[i];
    } 
    return result;
}
#endif
