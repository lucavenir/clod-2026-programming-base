#:sdk MSTest.Sdk@4.5.2

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static ConsegnaStudente;

// 16 — NARDER ALBERTO — Traccia D — Esercizio 2
// Adattamento: classe contenitore e modificatori public static.
// Fonte: exams/consegne/d/esame_2.cs
public static class ConsegnaStudente
{
    public static int CountRequiredBookBoxes(List<int> bookWeightsGrams, int maxBoxWeightGrams)
    {
        if (maxBoxWeightGrams <= 0)
            return -1;

        if (bookWeightsGrams == null)
            return -1;

        if (bookWeightsGrams.Count == 0)
            return 0;

        int boxes = 1;
        int currentBoxWeight = 0;

        foreach (int weight in bookWeightsGrams)
        {
           
            if (weight <= 0 || weight > maxBoxWeightGrams)
                return -1;

            
            if (currentBoxWeight + weight > maxBoxWeightGrams)
            {
                boxes++;
                currentBoxWeight = 0;
            }

            
            currentBoxWeight += weight;
        }

        return boxes;
    }
}

[TestClass]
public class Esercizio2Tests
{
    [TestMethod]
    public void BookBoxes_MatchExample()
    {
        Assert.AreEqual(3, CountRequiredBookBoxes([400, 500, 300, 600, 200], 1000));
    }

    [TestMethod]
    public void BookBoxes_ReturnZeroForNoBooksWithValidCapacity()
    {
        Assert.AreEqual(0, CountRequiredBookBoxes([], 1000));
    }

    [TestMethod]
    public void BookBoxes_RejectZeroCapacityEvenWithoutBooks()
    {
        Assert.AreEqual(-1, CountRequiredBookBoxes([], 0));
    }

    [TestMethod]
    public void BookBoxes_RejectNegativeCapacity()
    {
        Assert.AreEqual(-1, CountRequiredBookBoxes([1], -10));
    }

    [TestMethod]
    public void BookBoxes_RejectZeroWeightEvenAfterValidBooks()
    {
        Assert.AreEqual(-1, CountRequiredBookBoxes([1000, 100, 0], 1000));
    }

    [TestMethod]
    public void BookBoxes_RejectNegativeWeight()
    {
        Assert.AreEqual(-1, CountRequiredBookBoxes([100, -1], 1000));
    }

    [TestMethod]
    public void BookBoxes_RejectBookAboveCapacity()
    {
        Assert.AreEqual(-1, CountRequiredBookBoxes([100, 1001], 1000));
    }

    [TestMethod]
    public void BookBoxes_AllowExactFitIncludingOneBookAtCapacity()
    {
        Assert.AreEqual(2, CountRequiredBookBoxes([400, 600, 1000], 1000));
    }

    [TestMethod]
    public void BookBoxes_KeepInputOrderEvenWhenReorderingWouldSaveABox()
    {
        Assert.AreEqual(3, CountRequiredBookBoxes([6, 6, 4, 4], 10));
    }

    [TestMethod]
    public void BookBoxes_KeepOneBoxWhenAllBooksFit()
    {
        Assert.AreEqual(1, CountRequiredBookBoxes([1, 2, 3], 10));
    }

}

#if false // Sorgente originale integrale, escluso dalla compilazione dei test.
// Fonte: exams/consegne/d/esame_2.cs
// Scrivi la funzione:
// int CountRequiredBookBoxes(List<int> bookWeightsGrams, int maxBoxWeightGrams)
// Una libreria deve imballare dei libri in scatole che reggono ciascuna al massimo maxBoxWeightGrams grammi.
// I libri vanno inseriti rigorosamente nell'ordine in cui compaiono nella lista:
// Finché il libro corrente entra nella scatola aperta senza superare maxBoxWeightGrams, lo inserisci nella scatola attuale.
// Se il libro corrente non ci sta, chiudi la scatola attuale, ne apri una nuova e vi inserisci il libro.
// Se maxBoxWeightGrams <= 0 oppure esiste almeno un libro con peso <= 0 o peso > maxBoxWeightGrams, restituisce -1.
// Se bookWeightsGrams è vuota (e maxBoxWeightGrams > 0), restituisce 0.


List<int> bookWeightsGrams = [400, 500, 300, 600, 200], maxBoxWeightGrams = 1000;

int CountRequiredBookBoxes(List<int> bookWeightsGrams, int maxBoxWeightGrams)
{
    if (maxBoxWeightGrams <= 0)
        return -1;

    if (bookWeightsGrams == null)
        return -1;

    if (bookWeightsGrams.Count == 0)
        return 0;

    int boxes = 1;
    int currentBoxWeight = 0;

    foreach (int weight in bookWeightsGrams)
    {
       
        if (weight <= 0 || weight > maxBoxWeightGrams)
            return -1;

        
        if (currentBoxWeight + weight > maxBoxWeightGrams)
        {
            boxes++;
            currentBoxWeight = 0;
        }

        
        currentBoxWeight += weight;
    }

    return boxes;
}
#endif
