#:sdk MSTest.Sdk@4.5.2

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static Exam.Program;

// 20 — PINATO EDDY — Traccia B — Esercizio 1
// Adattamento: classe contenitore e accesso statico per eseguire i test.
// Fonte: exams/consegne/b/Pinato_Eddy_exam_1.cs
// Firma (−5): esplicitato il tipo di ritorno richiesto.
// Intervento (−5): corretto il confronto del for, lette le tuple della lista
// e raccolto un importo per sosta. Conservate le formule e le percentuali della consegna.
namespace Exam
{
    class Program
    {
        public static List<double> CalculateParkingFees(List<(int Hours, bool IsResident, bool IsElectric)> stays)
        {
            List<double> costi = [];
            for (int i = 0; i < stays.Count; i++)
            {
                var (Hours, IsResident, IsElectric) = stays[i];
                double Maxcosto = 15.00;
                if (Hours < 0)
                {
                    Maxcosto = Maxcosto - 16.00;
                }
                else if (Hours == 0)
                {
                    Maxcosto = Maxcosto - 15.00;
                }
                else
                {
                    if (Hours <= 2)
                    {
                        Maxcosto = Maxcosto - 4.00;
                    }
                    else if (Hours > 2)
                    {
                        Maxcosto = Maxcosto + 1.50;
                    }

                    if (IsResident)
                    {
                        Maxcosto = Maxcosto * 0.25;
                    }
                    else if (IsElectric)
                    {
                        Maxcosto = Maxcosto * 0.50;
                    }
                }
                costi.Add(Maxcosto);
            }
            return costi;
        }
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
// Fonte: exams/consegne/b/Pinato_Eddy_exam_1.cs
using System;
using System.Linq;
using System.Collections.Generic;


namespace Exam
{
    class Program
    {
       

      List<double> stays =[
        (1, false,false), 
      (4,true,false), 
      (12,false,true), 
      (-2,false,false)];

        CalculateParkingFees
        (List<(int Hours, bool IsResident, bool IsElectric)> stays)
        {
           double Maxcosto = 15.00;
            for( int i = 0; i = stays.Count; i++)
            {
                if(Hours < 0)
                {
                    Maxcosto =  Maxcosto - 16.00;
                }elseif(Hours == 0);
                {
                     Maxcosto = Maxcosto - 15.00;
                }
                foreach (int Hours in collection)
                {
                    if(Hours <= 2)
                    {
                        return Maxcosto - 4.00;
                    }else if(Hours > 2){
                        return Maxcosto + 1.50;
                    }
                }
                if( IsResident == true)
                {
                    return Maxcosto * 0.25;
                }else if(isEletric == true)
                {
                    return Maxcosto * 0.50;
                }
            }
            return stays;
            
        }

        

    }
}
#endif
