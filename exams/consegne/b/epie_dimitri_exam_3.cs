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