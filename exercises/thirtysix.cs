#:sdk MSTest.Sdk@4.5.2

namespace thirtysix
{
    [TestClass]
    public class Track36Tests
    {
        static Dictionary<string, string> BuildProtectedRoutesMap(
            List<(string RawRoute, string RequiredRole, bool IsPublic)> endpoints
        )
        {
            return endpoints
                .Where(x => !x.IsPublic)
                .Select(x => (CleanRoute: x.RawRoute.Trim().ToLower(), CleanRole: x.RequiredRole.Trim().ToUpper()))
                .Where(x => x.CleanRoute.StartsWith("/api"))
                .GroupBy(x => x.CleanRoute)
                .ToDictionary(x => x.Key, x => x.First().CleanRole)
                ;
        }

        [TestMethod]
        public void Should_Trim_Route_Keys()
        {
            var result = BuildProtectedRoutesMap([(" \t/api/users\n ", "ADMIN", false)]);

            CollectionAssert.AreEqual(new[] { "/api/users" }, result.Keys.ToArray(),
                "La chiave deve essere la rotta senza spazi bianchi iniziali e finali.");
        }

        [TestMethod]
        public void Should_Lowercase_Route_Keys()
        {
            var result = BuildProtectedRoutesMap([("/API/Users", "ADMIN", false)]);

            CollectionAssert.AreEqual(new[] { "/api/users" }, result.Keys.ToArray(),
                "La chiave deve essere la rotta tutta in minuscolo.");
        }

        [TestMethod]
        public void Should_Trim_Role_Values()
        {
            var result = BuildProtectedRoutesMap([("/api/users", " \tADMIN\n ", false)]);

            Assert.AreEqual("ADMIN", result.GetValueOrDefault("/api/users"),
                "Il ruolo deve essere privo di spazi bianchi iniziali e finali.");
        }

        [TestMethod]
        public void Should_Uppercase_Role_Values()
        {
            var result = BuildProtectedRoutesMap([("/api/users", "AppAdmin", false)]);

            Assert.AreEqual("APPADMIN", result.GetValueOrDefault("/api/users"),
                "Il ruolo deve essere tutto in maiuscolo.");
        }

        [TestMethod]
        public void Should_Exclude_Public_Routes()
        {
            var result = BuildProtectedRoutesMap([("/api/login", "GUEST", true)]);

            Assert.AreEqual(0, result.Count,
                "Una rotta pubblica deve essere esclusa anche se inizia con /api.");
        }

        [TestMethod]
        public void Should_Exclude_Routes_With_Api_Only_In_The_Middle()
        {
            var result = BuildProtectedRoutesMap([("/internal/api/users", "ADMIN", false)]);

            Assert.AreEqual(0, result.Count,
                "La rotta deve iniziare con /api per poter essere inclusa.");
        }

        [TestMethod]
        public void Should_Include_The_Bare_Api_Route()
        {
            var result = BuildProtectedRoutesMap([("/api", "ADMIN", false)]);

            Assert.IsTrue(result.ContainsKey("/api"),
                "La rotta /api è valida anche senza caratteri successivi.");
        }

        [TestMethod]
        public void Should_Include_Routes_With_No_Slash_After_The_Api_Prefix()
        {
            var result = BuildProtectedRoutesMap([("/apiary/users", "ADMIN", false)]);

            Assert.IsTrue(result.ContainsKey("/apiary/users"),
                "Il prefisso /api può essere seguito da qualsiasi carattere.");
        }

        [TestMethod]
        public void Should_Map_Multiple_Routes_To_Their_Respective_Roles()
        {
            var result = BuildProtectedRoutesMap(
                [("/api/users", "ADMIN", false), ("/api/orders", "USER", false)]
            );
            var expected = new[]
            {
                KeyValuePair.Create("/api/users", "ADMIN"),
                KeyValuePair.Create("/api/orders", "USER")
            };

            CollectionAssert.AreEquivalent(expected, result.ToArray(),
                "Ogni rotta protetta deve essere associata al proprio ruolo.");
        }

        [TestMethod]
        public void Should_Return_An_Empty_Map_For_An_Empty_List()
        {
            var result = BuildProtectedRoutesMap([]);

            Assert.AreEqual(0, result.Count,
                "Una lista di rotte vuota deve produrre un dizionario vuoto.");
        }
    }
}
