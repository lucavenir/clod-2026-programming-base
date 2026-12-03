#:sdk MSTest.Sdk@4.5.2

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static ConsegnaStudente;

// 16 — NARDER ALBERTO — Traccia D — Esercizio 3
// Adattamento: classe contenitore e modificatori public static.
// Fonte: exams/consegne/d/esame_3.cs
public static class ConsegnaStudente
{
    public static List<string> DetectHardBrakings(List<(string Time, int SpeedKmh)> telemetry)
    {
        List<string> hardBrakings = new List<string>();

        if (telemetry == null || telemetry.Count < 2)
            return hardBrakings;

        for (int i = 1; i < telemetry.Count; i++)
        {
            int previousSpeed = telemetry[i - 1].SpeedKmh;
            int currentSpeed = telemetry[i].SpeedKmh;

            if (previousSpeed - currentSpeed >= 15)
            {
                hardBrakings.Add(telemetry[i].Time);
            }
        }

        return hardBrakings;


    }
}

[TestClass]
public class Esercizio3Tests
{
    [TestMethod]
    public void HardBrakings_MatchExample()
    {
        var result = DetectHardBrakings([("09:00", 30), ("09:01", 28), ("09:02", 10), ("09:03", 25), ("09:04", 10)]);
        CollectionAssert.AreEqual(new string[] { "09:02", "09:04" }, result);
    }

    [TestMethod]
    public void HardBrakings_IncludeExactly15AndConsecutiveBrakings()
    {
        var result = DetectHardBrakings([("09:00", 60), ("09:01", 45), ("09:02", 30), ("09:03", 16), ("09:04", 0)]);
        CollectionAssert.AreEqual(new string[] { "09:01", "09:02", "09:04" }, result);
    }

    [TestMethod]
    public void HardBrakings_IgnoreAccelerationAndSmallerDrops()
    {
        Assert.AreEqual(0, DetectHardBrakings([("09:00", 10), ("09:01", 40), ("09:02", 26), ("09:03", 12), ("09:04", 12)]).Count);
    }

    [TestMethod]
    public void HardBrakings_ReturnEmptyForSingleReading()
    {
        Assert.AreEqual(0, DetectHardBrakings([("09:00", 30)]).Count);
    }

    [TestMethod]
    public void HardBrakings_ReturnEmptyForNoReadings()
    {
        Assert.AreEqual(0, DetectHardBrakings([]).Count);
    }
}

#if false // Sorgente originale integrale, escluso dalla compilazione dei test.
// Fonte: exams/consegne/d/esame_3.cs
// Scrivi la funzione:
// List<string> DetectHardBrakings(List<(string Time, int SpeedKmh)> telemetry)
// Un ciclocomputer registra ogni minuto l'orario e la velocità in km/h.
// Una frenata brusca si verifica quando la velocità di una rilevazione diminuisce di almeno 15 km/h rispetto alla rilevazione immediatamente precedente
// (ovvero precedente - corrente >= 15).
// La funzione restituisce la lista di tutti gli orari (Time) in cui si è verificata una frenata brusca, in ordine cronologico.
// Se la lista ha meno di 2 rilevazioni o non ci sono frenate brusche, restituisce una lista vuota.

List<(string Time, int SpeedKmh)> input = [("09:00", 30), ("09:01", 28), ("09:02", 10), ("09:03", 25), ("09:04", 10)];

List<string> DetectHardBrakings(List<(string Time, int SpeedKmh)> telemetry)
{
    List<string> hardBrakings = new List<string>();

    if (telemetry == null || telemetry.Count < 2)
        return hardBrakings;

    for (int i = 1; i < telemetry.Count; i++)
    {
        int previousSpeed = telemetry[i - 1].SpeedKmh;
        int currentSpeed = telemetry[i].SpeedKmh;

        if (previousSpeed - currentSpeed >= 15)
        {
            hardBrakings.Add(telemetry[i].Time);
        }
    }

    return hardBrakings;


}
#endif
