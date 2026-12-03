#:sdk MSTest.Sdk@4.5.2

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static ConsegnaStudente;

// 10 — GRATTONI GABRIELE — Traccia D — Esercizio 2
// Adattamento: classe contenitore e modificatori public static.
// Fonte: exams/consegne/d/Grattoni_Gabriele_exam_2.cs
public static class ConsegnaStudente
{
    public static int CountRequiredBookBoxes(List<int> bookWeightsGrams, int maxBoxWeightGrams)
    {
        if (bookWeightsGrams.Count == 0 && maxBoxWeightGrams > 0)
            return 0;
        if (maxBoxWeightGrams <= 0)
            return -1;

        int counter = 1;
        int packageSum = 0;

        foreach (var i in bookWeightsGrams)
        {

            if (i <= 0 || i > maxBoxWeightGrams)
                return -1;

            if (packageSum + i > maxBoxWeightGrams)
            {
                counter++;
                packageSum = 0;
                packageSum += i;

            }
            else
            {
                packageSum += i;
            }

        }



        return counter;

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
// Fonte: exams/consegne/d/Grattoni_Gabriele_exam_2.cs
List<int> bookWeightsGrams = [400, 500, 300, 600, 200];
int maxBoxWeightGrams = 1000;

System.Console.WriteLine(CountRequiredBookBoxes(bookWeightsGrams, maxBoxWeightGrams));


int CountRequiredBookBoxes(List<int> bookWeightsGrams, int maxBoxWeightGrams)
{
    if (bookWeightsGrams.Count == 0 && maxBoxWeightGrams > 0)
        return 0;
    if (maxBoxWeightGrams <= 0)
        return -1;

    int counter = 1;
    int packageSum = 0;

    foreach (var i in bookWeightsGrams)
    {

        if (i <= 0 || i > maxBoxWeightGrams)
            return -1;

        if (packageSum + i > maxBoxWeightGrams)
        {
            counter++;
            packageSum = 0;
            packageSum += i;

        }
        else
        {
            packageSum += i;
        }

    }



    return counter;

}
#endif
