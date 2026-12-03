/*
Esercizio 3 (35 Punti) — Torneo di Giochi da Tavolo

Data una lista di risultati di partite, 
calcola e restituisce un dizionario che associa a ciascuna gilda (Guild) 
il punteggio totale accumulato dai suoi giocatori.
I risultati con IsDisqualified == true devono essere ignorati.
I risultati con Points < 0 devono essere ignorati.
Le gilde che non hanno alcun risultato valido non devono comparire nel dizionario restituito.

Esempio:
Input:  
[("Anna", "Lupi", 10, false), 
("Marco", "Lupi", 5, true), 
("Luca", "Corvi", -3, false), 
("Sara", "Lupi", 8, false), 
("Paolo", "Orsi", 12, false)]

Output: 
{ "Lupi": 18, "Orsi": 12 }
*/

Dictionary<string, int> CalculateGuildScores(List<(string Player, string Guild, int Points, bool IsDisqualified)> matches)
{
    Dictionary<string, int> result = new Dictionary<string, int> ();
    foreach ((string, int) aggregazione in matches)
    {
        if (matches.IsDisqualified || matches.Points < 0)
        {
            result = result;
        }
        else
        {
            result = result.Count;
        }
        string gilda = aggregazione.Item1;
        int punteggio = aggregazione.Item1;
    }
    if (Points < 0)
    {
            
    }
}