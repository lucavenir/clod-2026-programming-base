#:sdk MSTest.Sdk@4.5.2

using static CloudBilling;

/*
Esercizio 32: Fatturazione Servizi Cloud
In un sistema come AWS (o GCP, o Azure, o chi per loro), si fattura spesso “a consumo”, similmente a quanto visto in un esercizio precedente dove calcolavamo quanto costava lo spazio cloud, considerate alcune regole.

Immaginate di dover calcolare la fattura che deve pagare l’ITS per l’utilizzo di Azure, e nel far ciò dobbiamo considerare:
Gli utenti che hanno usato qualche servizio
Se gli utenti hanno usato qualche convenzione / codice sconto
Il costo unitario dei servizi utilizzati (ad esempio lo storage RAM ha un costo, quello secondario, e.g. SSD, ne ha un altro, mentre l’uso di CPU ne ha un altro ancora, etc.)

Per semplificare, supponiamo di avere un listino prezzi, Dictionary<string, decimal> pricePerUnit, che associa ad ogni servizio il suo costo unitario (e.g. ”CPU” → 0.50).

Per calcolare il prezzo che ogni utente dell’ITS deve pagare, ci sono ulteriori regole:
Ovviamente, per ogni utilizzo, dobbiamo calcolare Units * pricePerUnit[ResourceType]
(chiaramente, se la risorsa non è nel listino prezzi, il costo è 0).
In più, alcuni utenti hanno uno sconto studenti del 15% sul loro totale, ma solo se il loro totale lordo supera €100.0
Infine, si sottolinea che devono essere computati solo gli utenti che hanno un totale netto da pagare strettamente maggiore di 0.

Scrivi quindi la funzione che, prima con for/while, e poi senza usare cicli for/while, risolve questo problema.

Ad esempio.

INPUT
pricelist: { "VM_SMALL": 10.0, "DB_PRO": 50.0 }
tenants: [
  ("Luca Venir", true,  [("VM_SMALL", 2), ("DB_PRO", 2)]),
  ("Antonio Cristiano", false, [("VM_SMALL", 3)]),
  ("Franco Piero", true,  [])
]

OUTPUT
{
  "Luca Venir": 102.0,
  "Antonio Cristiano": 30.0
}

Questo perché:
Luca Venir paga 2*10+50*2=120, ma poi ha lo sconto, quindi -15% sul totale, ottenendo 102
Antonio Cristiano paga 3*10=30, e non ha sconti, quindi quello è
Franco Piero non ha niente da pagare, quindi non compare nell’output
*/




/*
pricelist: { "VM_SMALL": 2.0, "DB_PRO": 10.0 }
tenants: [
  ("Luca Venir", true,  [("VM_SMALL", 2), ("DB_PRO", 2), ("NON_ESISTE", 99)]),
  ("Antonio Cristiano", false, [("VM_SMALL", 3)]),
  ("Franco Piero", true,  [])
]
*/

public static class CloudBilling
{
    public static Dictionary<string, double> ComputePricesByStudent(
        Dictionary<string, double> pricelist,
        List<(
            string FullName,
            bool IsStudent,
            List<(string ServiceName, int MinutesUsed)> ServicesUsed
        )> input
    )
    {
        return input
            .Select(element =>
            {
                var TotalSpent = element.ServicesUsed
                    .Where(service => pricelist.ContainsKey(service.ServiceName))
                    .Where(service => service.MinutesUsed > 0)
                    .Aggregate(.0, (sum, element) => sum + element.MinutesUsed * pricelist[element.ServiceName]);
                if (TotalSpent > 100 && element.IsStudent)
                {
                    TotalSpent *= 1 - .15;
                }
                return (element.FullName, TotalSpent);
            })
            .Where(element => element.TotalSpent > 0)
            .ToDictionary(
                element => element.FullName,
                element => element.TotalSpent
            )
            ;
    }

    public static Dictionary<string, decimal> FatturazioneServiziCloud(Dictionary<string, decimal> pricePerUnit, List<(string fullName,
    bool isStudent, List<(string, float)> servisesUsed)> customers)
    {
        return customers
        .Where(customer =>
            customer.servisesUsed
            .Any(service => pricePerUnit.ContainsKey(service.Item1) && service.Item2 > 0))
            .ToDictionary(
                customer => customer.fullName,
                customer =>
                {
                    var res = customer.servisesUsed.Aggregate(
                        (decimal)0.0,
                        (sum, service) => sum + pricePerUnit[service.Item1] * (decimal)service.Item2
                        );
                    return (customer.isStudent && res > 100) ? res * (decimal)0.85 : res;
                }
            );
    }
}



[TestClass]
public class CloudBillingTests
{
    private const double Tolerance = 0.000000001;

    [TestMethod]
    public void Should_ReturnExpectedInvoices_When_UsingExerciseExample()
    {
        var pricelist = new Dictionary<string, double> { ["VM_SMALL"] = 10, ["DB_PRO"] = 50 };

        var result = ComputePricesByStudent(pricelist, [
            ("Luca Venir", true, [("VM_SMALL", 2), ("DB_PRO", 2)]),
            ("Antonio Cristiano", false, [("VM_SMALL", 3)]),
            ("Franco Piero", true, []),
        ]);

        Assert.AreEqual(2, result.Count);
        Assert.AreEqual(102, result["Luca Venir"], Tolerance);
        Assert.AreEqual(30, result["Antonio Cristiano"], Tolerance);
        Assert.IsFalse(result.ContainsKey("Franco Piero"),
            "Chi non ha utilizzato servizi non compare in fattura.");
    }

    [TestMethod]
    public void Should_SumAllUsage_When_AServiceAppearsMoreThanOnce()
    {
        var pricelist = new Dictionary<string, double> { ["CPU"] = 0.50, ["SSD"] = 1.25 };

        var result = ComputePricesByStudent(pricelist, [
            ("Luca", false, [("CPU", 3), ("SSD", 2), ("CPU", 4)]),
        ]);

        Assert.AreEqual(6, result["Luca"], Tolerance,
            "Per ogni utilizzo si moltiplicano le unità per il prezzo unitario.");
    }

    [TestMethod]
    public void Should_IgnoreUnknownServices_When_KnownServicesAlsoAppear()
    {
        var pricelist = new Dictionary<string, double> { ["CPU"] = 50 };

        var result = ComputePricesByStudent(pricelist, [
            ("Luca", true, [("CPU", 2), ("SCONOSCIUTO", 500)]),
        ]);

        Assert.AreEqual(100, result["Luca"], Tolerance,
            "Le risorse fuori listino valgono zero anche nel calcolo della soglia.");
    }

    [TestMethod]
    public void Should_OmitTenant_When_AllUsedServicesAreUnknown()
    {
        var pricelist = new Dictionary<string, double> { ["CPU"] = 50 };

        var result = ComputePricesByStudent(pricelist, [
            ("Luca", false, [("SCONOSCIUTO", 10)]),
        ]);

        Assert.AreEqual(0, result.Count);
    }

    [TestMethod]
    public void Should_ReturnEmptyDictionary_When_TenantListIsEmpty()
    {
        var pricelist = new Dictionary<string, double> { ["CPU"] = 50 };

        var result = ComputePricesByStudent(pricelist, []);

        Assert.AreEqual(0, result.Count);
    }

    [TestMethod]
    public void Should_ReturnEmptyDictionary_When_PriceListIsEmpty()
    {
        var result = ComputePricesByStudent([], [
            ("Luca", true, [("CPU", 10)]),
        ]);

        Assert.AreEqual(0, result.Count);
    }

    [TestMethod]
    [DataRow(99.99, 99.99)]
    [DataRow(100.00, 100.00)]
    [DataRow(100.01, 85.0085)]
    public void Should_ApplyStudentDiscount_OnlyWhen_GrossTotalExceeds100(
        double grossTotal, double expectedNetTotal)
    {
        var pricelist = new Dictionary<string, double> { ["CPU"] = grossTotal };

        var result = ComputePricesByStudent(pricelist, [
            ("Luca", true, [("CPU", 1)]),
        ]);

        Assert.AreEqual(expectedNetTotal, result["Luca"], Tolerance,
            "Lo sconto del 15% si applica solo se il totale lordo supera €100.");
    }

    [TestMethod]
    public void Should_ChargeFullPrice_When_NonStudentExceeds100()
    {
        var pricelist = new Dictionary<string, double> { ["CPU"] = 60 };

        var result = ComputePricesByStudent(pricelist, [
            ("Luca", false, [("CPU", 2)]),
        ]);

        Assert.AreEqual(120, result["Luca"], Tolerance,
            "Lo sconto spetta solo agli studenti.");
    }

    [TestMethod]
    public void Should_IncludeOnlyTenants_With_StrictlyPositiveNetTotals()
    {
        var pricelist = new Dictionary<string, double> { ["CPU"] = 0.01 };

        var result = ComputePricesByStudent(pricelist, [
            ("Totale negativo", false, [("CPU", -1)]),
            ("Totale positivo", true, [("CPU", 1)]),
        ]);

        CollectionAssert.AreEquivalent(new[] { "Totale positivo" }, result.Keys.ToArray(),
            "Il totale netto deve essere strettamente maggiore di zero.");
        Assert.AreEqual(0.01, result["Totale positivo"], Tolerance);
    }
}
