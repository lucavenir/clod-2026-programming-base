#:sdk MSTest.Sdk@4.5.2

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static ConsegnaStudente;

// 02 — BON DANIEL — Traccia B — Esercizio 2
// Adattamento: classe contenitore e modificatori public static.
// Fonte: exams/consegne/b/Bon_Daniel_exam_2.cs
public static class ConsegnaStudente
{
    public static int CalculateElevatorEnergy(int startFloor, List<int> requestedFloors)
    {
        int somma =0;
        foreach(var element in requestedFloors)
        {
            if(startFloor!=element)
                somma += Elevator(startFloor,element,0);
            Console.WriteLine(somma);
            startFloor=element;
        }
        return somma;
    }

    public static int Elevator(int startFloor, int requestedFloors, int Energy)
    {
        Energy=0;
        if(startFloor==requestedFloors){
            Energy+=2;
            return Energy;
        }
        if (startFloor < requestedFloors)
        {
            Energy+=3;
            startFloor++;
        }
        if (startFloor > requestedFloors)
        {
            Energy+=1;
            startFloor--;
        }

        return Energy + Elevator(startFloor,requestedFloors,Energy);
    }
}

[TestClass]
public class Esercizio2Tests
{
    [TestMethod]
    public void ElevatorEnergy_MatchesExample()
    {
        Assert.AreEqual(26, CalculateElevatorEnergy(1, [4, 4, 2, 5]));
    }

    [TestMethod]
    public void ElevatorEnergy_IsZeroForNoRequests()
    {
        Assert.AreEqual(0, CalculateElevatorEnergy(3, []));
    }

    [TestMethod]
    public void ElevatorEnergy_IsZeroForRepeatedCurrentFloor()
    {
        Assert.AreEqual(0, CalculateElevatorEnergy(3, [3, 3, 3]));
    }

    [TestMethod]
    public void ElevatorEnergy_ChargesThreePerFloorUpAndDoorsOnce()
    {
        Assert.AreEqual(14, CalculateElevatorEnergy(2, [6]));
    }

    [TestMethod]
    public void ElevatorEnergy_ChargesOnePerFloorDownIncludingBasement()
    {
        Assert.AreEqual(6, CalculateElevatorEnergy(2, [-2]));
    }

    [TestMethod]
    public void ElevatorEnergy_ServesRequestsInOrderAndUpdatesCurrentFloor()
    {
        Assert.AreEqual(20, CalculateElevatorEnergy(-2, [0, -1, -1, 0, -2]));
    }

}

#if false // Sorgente originale integrale, escluso dalla compilazione dei test.
// Fonte: exams/consegne/b/Bon_Daniel_exam_2.cs
int startFloor = 1;
List <int> requestedFloors = [4, 4, 2, 5];

Console.WriteLine(CalculateElevatorEnergy(startFloor,requestedFloors));

int CalculateElevatorEnergy(int startFloor, List<int> requestedFloors)
{
    int somma =0;
    foreach(var element in requestedFloors)
    {
        if(startFloor!=element)
            somma += Elevator(startFloor,element,0);
        Console.WriteLine(somma);
        startFloor=element;
    }
    return somma;
}

int Elevator(int startFloor, int requestedFloors, int Energy)
{
    Energy=0;
    if(startFloor==requestedFloors){
        Energy+=2;
        return Energy;
    }
    if (startFloor < requestedFloors)
    {
        Energy+=3;
        startFloor++;
    }
    if (startFloor > requestedFloors)
    {
        Energy+=1;
        startFloor--;
    }

    return Energy + Elevator(startFloor,requestedFloors,Energy);
}
#endif
