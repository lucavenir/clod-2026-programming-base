#:sdk MSTest.Sdk@4.5.2
/*
INPUT
[
  ("mrossi",   true,  ["USER", "ADMIN", "EDITOR"]),
  ("lbianchi", false, ["ROOT", "USER"]),
  ("gverdi",   true,  ["USER", "VIEWER"]),
  ("aneri",    true,  ["BILLING"])
]

OUTPUT
[
  "mrossi (3 roles)",
  "aneri (1 roles)"
]
*/
namespace thirtyeight
{
    [TestClass]
    public class Track38Tests
    {
        // I nomi dei ruoli sono già in maiuscolo e senza spazi.
        // Gli username sono univoci e ogni utente ha una lista di ruoli senza duplicati.
        // Le voci del report possono essere restituite in qualsiasi ordine.
        static List<string> BuildSecurityReport(
            List<(string Username, bool IsActive, List<string> Roles)> users
        )
        {
            const List<string> criticalRoles = ["ROOT", "BILLING", "ADMIN"];

            List<string> result = [];
            foreach (var (Username, IsActive, Roles) in users)
            {
                if (IsActive && Roles.Any(x => criticalRoles.Contains()))
                {
                    result.Add($"{x.Username} ({x.Roles.Count} roles)");
                }
            }
            return result;

            return users
                .Where(x => x.IsActive)
                .Where(x => x.Roles.Any(x => criticalRoles.Contains()))
                .Select(x => $"{x.Username} ({x.Roles.Count} roles)")
                .ToList();
        }

        [TestMethod]
        public void Should_Recognize_All_Three_Critical_Roles()
        {
            var result = BuildSecurityReport(
                [
                    ("mrossi", true, ["ADMIN"]),
                    ("lbianchi", true, ["ROOT"]),
                    ("aneri", true, ["BILLING"])
                ]
            );

            CollectionAssert.AreEquivalent(
                new[] { "mrossi (1 roles)", "lbianchi (1 roles)", "aneri (1 roles)" }, result,
                "Ciascuno dei ruoli admin, root e billing è sufficiente per includere un utente attivo.");
        }

        [TestMethod]
        public void Should_Report_One_Entry_With_The_Total_Role_Count()
        {
            var result = BuildSecurityReport([("mrossi", true, ["user", "ADMIN", "ROOT"])]);

            CollectionAssert.AreEqual(new[] { "mrossi (3 roles)" }, result,
                "L'utente deve comparire una sola volta e il conteggio deve includere tutti i suoi ruoli.");
        }

        [TestMethod]
        public void Should_Exclude_Inactive_Users_With_Critical_Roles()
        {
            var result = BuildSecurityReport([("lbianchi", false, ["ROOT"])]);

            Assert.AreEqual(0, result.Count,
                "Un utente inattivo deve essere escluso anche se possiede un ruolo critico.");
        }

        [TestMethod]
        public void Should_Exclude_Active_Users_Without_A_Critical_Role()
        {
            var result = BuildSecurityReport([("gverdi", true, ["user", "superadmin"])]);

            Assert.AreEqual(0, result.Count,
                "Un utente attivo deve possedere un ruolo critico. Superadmin è un ruolo diverso da admin.");
        }

        [TestMethod]
        public void Should_Exclude_Users_With_No_Roles()
        {
            var result = BuildSecurityReport([("gverdi", true, [])]);

            Assert.AreEqual(0, result.Count,
                "Un utente attivo senza ruoli deve essere escluso dal report.");
        }

        [TestMethod]
        public void Should_Return_An_Empty_Report_For_An_Empty_User_List()
        {
            var result = BuildSecurityReport([]);

            Assert.AreEqual(0, result.Count,
                "Una lista di utenti vuota deve produrre un report vuoto.");
        }
    }
}
