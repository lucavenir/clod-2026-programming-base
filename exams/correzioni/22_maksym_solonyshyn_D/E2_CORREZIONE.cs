#:sdk MSTest.Sdk@4.5.2

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static FundamentsOfPrograming.solonyshyn_maksym_exam_2;

// 22 — SOLONYSHYN MAKSYM — Traccia D — Esercizio 2
// Adattamento: classe originale con namespace a blocco per ospitare i test.
// Fonte: exams/consegne/d/solonyshyn_maksym_exam_2.cs
namespace FundamentsOfPrograming
{
    public class solonyshyn_maksym_exam_2
    {
        public static int CountRequiredBookBoxes(List<int> bookWeightsGrams, int maxBoxWeightGrams)
        {
            int count = 1, boxWeight = 0;
            if (maxBoxWeightGrams <= 0 || bookWeightsGrams.Any(book => book <= 0 || book > maxBoxWeightGrams)) return -1;
            else if (bookWeightsGrams.Count == 0) return 0;
            foreach (var book in bookWeightsGrams)
            {
                if (boxWeight + book > maxBoxWeightGrams)
                {
                    boxWeight = 0;
                    count++;
                }
                boxWeight += book;
            }
            return count;
        }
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
// Fonte: exams/consegne/d/solonyshyn_maksym_exam_2.cs
﻿namespace FundamentsOfPrograming;

public class solonyshyn_maksym_exam_2
{
    public static int CountRequiredBookBoxes(List<int> bookWeightsGrams, int maxBoxWeightGrams)
    {
        int count = 1, boxWeight = 0;
        if (maxBoxWeightGrams <= 0 || bookWeightsGrams.Any(book => book <= 0 || book > maxBoxWeightGrams)) return -1;
        else if (bookWeightsGrams.Count == 0) return 0;
        foreach (var book in bookWeightsGrams)
        {
            if (boxWeight + book > maxBoxWeightGrams)
            {
                boxWeight = 0;
                count++;
            }
            boxWeight += book;
        }
        return count;
    }
}
#endif
