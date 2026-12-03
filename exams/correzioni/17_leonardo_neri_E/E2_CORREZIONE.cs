#:sdk MSTest.Sdk@4.5.2

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static ConsegnaStudente;

// 17 — NERI LEONARDO — Traccia E — Esercizio 2
// Adattamento: classe contenitore e modificatori public static.
// Codice della consegna e test della traccia E.
// Fonte: exams/consegne/e/Neri_Leonardo_exam_2.cs
public static class ConsegnaStudente
{
    public static Dictionary<int, int> ComputeMinimalChange(int amountCents){
        Dictionary<int,int> result = [];
        List<int> coins = [200,100,50,20,10,5,2,1];
        int currentCents = amountCents;
        while (currentCents>0){
            foreach(var coin in coins){
                if(currentCents >= coin){
                    if (!result.ContainsKey(coin)){
                        result[coin] = 0;
                    }
                    result[coin]++;
                    currentCents -= coin;
                    break;
                }else{
                    coins.Where(x=>x!=coin);   
                }
            }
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
// Fonte: exams/consegne/e/Neri_Leonardo_exam_2.cs
// Dictionary<int, int> results = [];
// results = ComputeMinimalChange(433);

// foreach(var res in results){
//     Console.WriteLine("["+res.Key+", "+res.Value+"]");
// }

Dictionary<int, int> ComputeMinimalChange(int amountCents){
    Dictionary<int,int> result = [];
    List<int> coins = [200,100,50,20,10,5,2,1];
    int currentCents = amountCents;
    while (currentCents>0){
        foreach(var coin in coins){
            if(currentCents >= coin){
                if (!result.ContainsKey(coin)){
                    result[coin] = 0;
                }
                result[coin]++;
                currentCents -= coin;
                break;
            }else{
                coins.Where(x=>x!=coin);   
            }
        }
    }
    return result;
}
#endif
