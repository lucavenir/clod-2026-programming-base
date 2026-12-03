# **Fondamenti di Programmazione (C\#) — Esame Finale: Traccia A**

## **Istruzioni e Consegna**

> * Implementa ciascuna funzione richiesta rispettando **tassativamente** il nome della funzione, i parametri e il tipo di ritorno indicati in C\# (penale: **\-5 punti** per ogni firma non conforme).  
> * Puoi scrivere eventuali funzioni di supporto nello stesso file dell'esercizio.  
> * Invia **3 file separati** all'indirizzo **luca.venir@itsaltoadriatico.it**, **RISPONDENDO ALLA MAIL CHE VI È ARRIVATA CON IL TESTO DELL'ESAME**:  
  * cognome\_nome\_exam\_1.cs  
  * cognome\_nome\_exam\_2.cs  
  * cognome\_nome\_exam\_3.cs

(Penale: **\-3 punti** se i file consegnati non rispettano queste indicazioni).

## **Esercizio 1 (25 Punti) — Biglietteria del Cinema**

Scrivi la funzione:

List\<double\> CalculateCinemaTicketPrices(List\<(int Age, bool IsStudent, bool IsWeekend)\> requests)

La funzione riceve una lista di richieste di biglietti e restituisce una nuova lista contenente il prezzo in Euro calcolato per ciascuna richiesta, nello stesso ordine, secondo queste regole:

> * Se Age \< 0 → il prezzo è \-1.0 (richiesta non valida).  
> * Se Age \< 12 → prezzo base 5.00€.  
> * Se Age \>= 65 → prezzo base 6.00€.  
> * In tutti gli altri casi (12 \<= Age \< 65): prezzo base 7.50€ se IsStudent \== true, altrimenti 10.00€.  
> * Se la richiesta è valida (Age \>= 0\) e IsWeekend \== true, si aggiunge un supplemento fisso di 1.50€ al prezzo base.

**Esempio:**

Input:  \[(10, false, false), (22, true, true), (70, false, true), (-3, false, false)\]  
Output: \[5.0, 9.0, 7.5, \-1.0\]

 

## **Esercizio 2 (40 Punti) — Compressione di una Melodia**

Scrivi la funzione:

List\<(string Note, int Count)\> CompressMelody(List\<string\> notes)

Un software musicale vuole comprimere una sequenza di note raggruppando **esclusivamente le note consecutive uguali** in coppie (Note, Count).

> * L'ordine originale della melodia deve essere preservato: se una nota ricompare più avanti dopo almeno una nota diversa, apre un nuovo blocco separato.  
> * Il confronto tra note è esatto (case-sensitive).  
> * Se la lista in input è vuota, restituisce una lista vuota.

**Esempio:**

Input:  \["DO", "DO", "DO", "RE", "MI", "MI", "DO"\]  
Output: \[("DO", 3), ("RE", 1), ("MI", 2), ("DO", 1)\]

 

## **Esercizio 3 (35 Punti) — Torneo di Giochi da Tavolo**

Scrivi la funzione:

Dictionary\<string, int\> CalculateGuildScores(List\<(string Player, string Guild, int Points, bool IsDisqualified)\> matches)

Data una lista di risultati di partite, calcola e restituisce un dizionario che associa a ciascuna gilda (Guild) il punteggio totale accumulato dai suoi giocatori.

> * I risultati con IsDisqualified \== true devono essere ignorati.  
> * I risultati con Points \< 0 devono essere ignorati.  
> * Le gilde che non hanno alcun risultato valido non devono comparire nel dizionario restituito.

**Esempio:**

Input:  \[("Anna", "Lupi", 10, false), ("Marco", "Lupi", 5, true), ("Luca", "Corvi", \-3, false), ("Sara", "Lupi", 8, false), ("Paolo", "Orsi", 12, false)\]  
Output: { "Lupi": 18, "Orsi": 12 }