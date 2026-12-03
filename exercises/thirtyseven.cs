#:sdk MSTest.Sdk@4.5.2

/*
INPUT
[
  ("   eu-weSt-1  ",    "srv-1", 40,  true),
  ("us-easT-1",    "srv-2", 120, true),
  ("EU-cenTral-1", "srv-3", 60,  true),
  ("eU-nortH-1  ",   "srv-4", 999, false)
]

OUTPUT
50.0 // media tra 40 e 60
*/

namespace thirtyseven
{
    [TestClass]
    public class Track37Tests
    {
        static double AverageHealthyEuropeanLatency(
            List<(string Region, string ServerId, int LatencyMs, bool IsHealthy)> measurements
        )
        {
            return measurements
                .Where(x => x.IsHealthy)
                .Where(x => x.Region.Trim().ToLower().StartsWith("eu-"))
                .Select(x => x.LatencyMs)
                .DefaultIfEmpty(0)
                .Average()
                ;
        }

        [TestMethod]
        public void Should_Preserve_The_Fractional_Part_Of_The_Average()
        {
            var result = AverageHealthyEuropeanLatency(
                [("eu-west-1", "srv-1", 40, true), ("eu-central-1", "srv-2", 41, true)]
            );

            Assert.AreEqual(40.5, result,
                "La media di 40 e 41 deve essere 40,5 millisecondi.");
        }

        [TestMethod]
        public void Should_Count_Each_Measurement_When_A_Server_Id_Repeats()
        {
            var result = AverageHealthyEuropeanLatency(
                [
                    ("eu-west-1", "srv-1", 20, true),
                    ("eu-west-1", "srv-1", 40, true),
                    ("eu-central-1", "srv-2", 90, true)
                ]
            );

            Assert.AreEqual(50.0, result,
                "La media deve includere tutte e tre le misurazioni, anche quando due hanno lo stesso ServerId.");
        }

        [TestMethod]
        public void Should_Exclude_Unhealthy_European_Servers()
        {
            var result = AverageHealthyEuropeanLatency(
                [("eu-west-1", "srv-1", 40, true), ("eu-north-1", "srv-2", 999, false)]
            );

            Assert.AreEqual(40.0, result,
                "La latenza di un server europeo non sano deve essere esclusa dalla media.");
        }

        [TestMethod]
        public void Should_Only_Include_Regions_Starting_With_The_Eu_Prefix()
        {
            var result = AverageHealthyEuropeanLatency(
                [
                    ("eu-west-1", "srv-1", 40, true),
                    ("europe-west-1", "srv-2", 120, true),
                    ("test-eu-west-1", "srv-3", 200, true)
                ]
            );

            Assert.AreEqual(40.0, result,
                "La regione deve iniziare con il prefisso eu-, incluso il trattino.");
        }

        [TestMethod]
        public void Should_Normalize_Region_Before_Checking_The_Prefix()
        {
            var result = AverageHealthyEuropeanLatency([(" \tEU-West-1\n ", "srv-1", 40, true)]);

            Assert.AreEqual(40.0, result,
                "La regione deve essere ripulita e convertita in minuscolo prima di verificare il prefisso eu-.");
        }

        [TestMethod]
        public void Should_Return_Zero_For_An_Empty_List()
        {
            var result = AverageHealthyEuropeanLatency([]);

            Assert.AreEqual(0.0, result,
                "Una lista di misurazioni vuota deve produrre una media di 0,0.");
        }

        [TestMethod]
        public void Should_Return_Zero_When_No_Measurement_Qualifies()
        {
            var result = AverageHealthyEuropeanLatency(
                [("us-east-1", "srv-1", 120, true), ("eu-north-1", "srv-2", 999, false)]
            );

            Assert.AreEqual(0.0, result,
                "Se nessuna misurazione soddisfa entrambi i requisiti, la media deve essere 0,0.");
        }
    }
}
