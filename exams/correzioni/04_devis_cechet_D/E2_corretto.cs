#:sdk MSTest.Sdk@4.5.2

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static ConsegnaStudente;

// 04 — CECHET DEVIS — Traccia D — Esercizio 2
// Adattamento: classe contenitore e modificatori public static.
// Conservato il limite di tempo sul caso che bloccava la consegna originale.
// Fonte: exams/consegne/d/cechet_devis_exam_2.cs
// Intervento (−2) — Un libro che raggiunge esattamente il limite entra nella scatola corrente.
// Intervento (−3) — Contata anche l’ultima scatola se contiene libri.
public static class ConsegnaStudente
{
    public static int CountRequiredBookBoxes(List<int> bookWeightsGrams, int maxBoxWeightGrams)
    {
        int boxes = 0;
        int gramsPerBox = 0;

        if (maxBoxWeightGrams <= 0) //Se la scatola regge 0 o meno grammi, restituisce -1
        {
            return -1;
        }

        if (bookWeightsGrams.Count == 0) //Se la lista è vuota, restituisce 0
        {
            return 0;
        }

        for (int i = 0; i < bookWeightsGrams.Count; i++)
        {
            if (bookWeightsGrams[i] <= 0 || bookWeightsGrams[i] > maxBoxWeightGrams) //Se il libro pesa 0 o meno grammi, oppure più di quanti ne possa contenere la scatola, restituisce -1
            {
                return -1;
            } else if (bookWeightsGrams.Count == 1) //Se c'è solo un libro, restituisce una sola box
            {
                return 1;
            } else if ((gramsPerBox + bookWeightsGrams[i]) <= maxBoxWeightGrams) //Se il peso dei libri sommati è minore di quello che può contenere la scatola, somma il peso dei libri
            {
                gramsPerBox += bookWeightsGrams[i];
            } else //Se il peso dei libri sommati è maggiore o uguale, "chiude" la scatola e ne "apre" una nuova, azzera il contatore del peso della scatola (vecchia), e torna al'elemento precedente (se non siamo al primo elemento), perché sennò nella nuova scatola verrebbe perso il primo elemento da inserirci
            {
                boxes++;
                gramsPerBox = 0;

                if (i > 0)
                {
                    i--;
                }
            }

            if (i == bookWeightsGrams.Count - 1 && gramsPerBox == 0) //Se all'ultimo elemento (vale solo quando c'è più di un elemento) il peso dei libri contenuti in una scatola è appena stato azzerato, "chiudi" la scatola
            {
                boxes++;
            }
        }

        return boxes + (gramsPerBox > 0 ? 1 : 0);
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
    [Timeout(1000)]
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
// Fonte: exams/consegne/d/cechet_devis_exam_2.cs
﻿int CountRequiredBookBoxes(List<int> bookWeightsGrams, int maxBoxWeightGrams)
{
    int boxes = 0;
    int gramsPerBox = 0;

    if (maxBoxWeightGrams <= 0) //Se la scatola regge 0 o meno grammi, restituisce -1
    {
        return -1;
    }

    if (bookWeightsGrams.Count == 0) //Se la lista è vuota, restituisce 0
    {
        return 0;
    }

    for (int i = 0; i < bookWeightsGrams.Count; i++)
    {
        if (bookWeightsGrams[i] <= 0 || bookWeightsGrams[i] > maxBoxWeightGrams) //Se il libro pesa 0 o meno grammi, oppure più di quanti ne possa contenere la scatola, restituisce -1
        {
            return -1;
        } else if (bookWeightsGrams.Count == 1) //Se c'è solo un libro, restituisce una sola box
        {
            return 1;
        } else if ((gramsPerBox + bookWeightsGrams[i]) < maxBoxWeightGrams) //Se il peso dei libri sommati è minore di quello che può contenere la scatola, somma il peso dei libri
        {
            gramsPerBox += bookWeightsGrams[i];
        } else //Se il peso dei libri sommati è maggiore o uguale, "chiude" la scatola e ne "apre" una nuova, azzera il contatore del peso della scatola (vecchia), e torna al'elemento precedente (se non siamo al primo elemento), perché sennò nella nuova scatola verrebbe perso il primo elemento da inserirci
        {
            boxes++;
            gramsPerBox = 0;

            if (i > 0)
            {
                i--;
            }
        }

        if (i == bookWeightsGrams.Count - 1 && gramsPerBox == 0) //Se all'ultimo elemento (vale solo quando c'è più di un elemento) il peso dei libri contenuti in una scatola è appena stato azzerato, "chiudi" la scatola
        {
            boxes++;
        }
    }

    return boxes;
}

/*
List<int> bookWeightsGrams = [400, 500, 300, 600, 200];
int maxBoxWeightGrams = 1000;
int result = CountRequiredBookBoxes(bookWeightsGrams, maxBoxWeightGrams);

Console.WriteLine(result);
*/
#endif
