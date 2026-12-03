#:sdk MSTest.Sdk@4.5.2

using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using static ConsegnaStudente;

// 08 — EPIE DIMITRI EWANG — Traccia B — Esercizio 3
// Adattamento: classe contenitore e modificatori public static.
// Fonte: exams/consegne/b/epie_dimitri_exam_3.cs
// Intervento (−2) — Rimossa l’aggiunta del titolo grezzo prima del controllo dello stock.
// Intervento (−3) — Creata una lista separata per ogni genere disponibile.
public static class ConsegnaStudente
{
    public static Dictionary<string, List<string>> GroupAvailableVinylsByGenre(List<(string Title, string Genre, int Stock)> catalog)
    {
        var availableVinyls = new Dictionary<string, List<string>>();
        int position = 0;
        string normGenre = "";
            foreach(var (Title, Genre, Stock) in catalog)
            {
                normGenre = Genre.Trim().ToUpper();
                
                if(Stock > 0)
                {
                    if (!availableVinyls.ContainsKey(normGenre))
                    {
                        availableVinyls[normGenre] = [];
                    }
                    var titles = availableVinyls[normGenre];
                    if(Stock == 1 && normGenre.Equals(Genre.Trim(), StringComparison.CurrentCultureIgnoreCase))
                    {   
                        titles.Add($"{Title.Trim()} [ULTIMA COPIA]");
                        availableVinyls[normGenre] = titles;
                    }

                        

                    if(Stock > 1 && normGenre.Equals(Genre.Trim(), StringComparison.CurrentCultureIgnoreCase))
                    {   
                        titles.Add($"{Title.Trim()} ({Stock} copie)");
                        availableVinyls[normGenre] = titles;
                    }
                    
                }
            
            }
     
        return availableVinyls;
    }
}

[TestClass]
public class Esercizio3Tests
{
    [TestMethod]
    public void AvailableVinyls_MatchExample()
    {
        var result = GroupAvailableVinylsByGenre([("  Kind of Blue ", "jazz", 3), ("Abbey Road", "Rock", 0),
            ("Dark Side", " rock ", 2), ("A Love Supreme", "JAZZ", 1)]);

        Assert.AreEqual(2, result.Count);
        CollectionAssert.AreEqual(new[] { "Kind of Blue (3 copie)", "A Love Supreme [ULTIMA COPIA]" }, result["JAZZ"]);
        CollectionAssert.AreEqual(new[] { "Dark Side (2 copie)" }, result["ROCK"]);
    }

    [TestMethod]
    public void AvailableVinyls_PreserveOrderAndDuplicatesWithinNormalizedGenre()
    {
        var result = GroupAvailableVinylsByGenre([("  Zeta ", " soft rock ", 2), ("Out", "Pop", -1),
            (" Alpha  Beta ", "Soft Rock", 1), ("Zeta", "SOFT ROCK", 2), ("Rest", "Pop", 0)]);

        Assert.AreEqual(1, result.Count);
        CollectionAssert.AreEqual(new[] { "Zeta (2 copie)", "Alpha  Beta [ULTIMA COPIA]", "Zeta (2 copie)" },
            result["SOFT ROCK"]);
    }

    [TestMethod]
    public void AvailableVinyls_OmitGenresWithOnlyNonPositiveStock()
    {
        Assert.AreEqual(0, GroupAvailableVinylsByGenre([("A", "Pop", 0), ("B", "Jazz", -2)]).Count);
    }

    [TestMethod]
    public void AvailableVinyls_ReturnEmptyForEmptyCatalog()
    {
        Assert.AreEqual(0, GroupAvailableVinylsByGenre([]).Count);
    }
}

#if false // Sorgente originale integrale, escluso dalla compilazione dei test.
// Fonte: exams/consegne/b/epie_dimitri_exam_3.cs
/*
Esercizio 3 (35 Punti) — Catalogo Vinili per Genere
Scrivi la funzione:
Dictionary<string, List<string>> GroupAvailableVinylsByGenre(List<(string Title, string Genre, int Stock)> catalog)
Dato il catalogo di un negozio di dischi, restituisce un dizionario che associa a ciascun genere la lista dei vinili
disponibili in negozio, mantenendo l'ordine in cui compaiono nel catalogo:

Vanno considerati solo i vinili con Stock > 0.
Le chiavi del dizionario (Genre) vanno pulite dagli spazi iniziali/finali e normalizzate interamente in MAIUSCOLO
(es. " jazz " e "Jazz" vanno raggruppati sotto "JAZZ").

Il titolo di ciascun vinile va pulito dagli spazi iniziali/finali (.Trim()) e formattato indicando la disponibilità:
Se Stock == 1 → formato "Titolo [ULTIMA COPIA]";
Se Stock > 1 → formato (ESEMPIO) "Titolo (3 copie)"

I generi senza alcun vinile disponibile non devono comparire nel dizionario.
Esempio:
Input:  [("  Kind of Blue ", "jazz", 3), ("Abbey Road", "Rock", 0), ("Dark Side", " rock ", 2), ("A Love Supreme", "JAZZ", 1)]
Output: { "JAZZ": ["Kind of Blue (3 copie)", "A Love Supreme [ULTIMA COPIA]"], "ROCK": ["Dark Side (2 copie)"] }


*/

using System.Runtime.CompilerServices;

Dictionary<string, List<string>> GroupAvailableVinylsByGenre(List<(string Title, string Genre, int Stock)> catalog)
{
    var availableVinyls = new Dictionary<string, List<string>>();
    List<string> titles = [];
    int position = 0;
    string normGenre = "";
        foreach(var (Title, Genre, Stock) in catalog)
        {
            normGenre = Genre.Trim().ToUpper();
            titles.Add(Title);
            
            if(Stock > 0)
            {
                if(Stock == 1 && normGenre.Equals(Genre.Trim(), StringComparison.CurrentCultureIgnoreCase))
                {   
                    titles.Add($"{Title.Trim()} [ULTIMA COPIA]");
                    availableVinyls[normGenre] = titles;
                }

                    

                if(Stock > 1 && normGenre.Equals(Genre.Trim(), StringComparison.CurrentCultureIgnoreCase))
                {   
                    titles.Add($"{Title.Trim()} ({Stock} copie)");
                    availableVinyls[normGenre] = titles;
                }
                
            }
        
        }
 
    return availableVinyls;
}
#endif
