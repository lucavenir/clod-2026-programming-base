# **Fondamenti di Programmazione (C\#) — Esame Finale: Traccia C**

## **Istruzioni e Consegna**

> * Implementa ciascuna funzione richiesta rispettando **tassativamente** il nome della funzione, i parametri e il tipo di ritorno indicati in C\# (penale: **\-5 punti** per ogni firma non conforme).  
> * Puoi scrivere eventuali funzioni di supporto nello stesso file dell'esercizio.  
> * Invia **3 file separati** all'indirizzo **luca.venir@itsaltoadriatico.it**, **RISPONDENDO ALLA MAIL CHE VI È ARRIVATA CON IL TESTO DELL'ESAME**:  
  * cognome\_nome\_exam\_1.cs  
  * cognome\_nome\_exam\_2.cs  
  * cognome\_nome\_exam\_3.cs

(Penale: **\-3 punti** se i file consegnati non rispettano queste indicazioni).

## **Esercizio 1 (25 Punti) — Spedizioni Pasticceria**

Scrivi la funzione:

List\<double\> CalculateBakeryShippingCosts(List\<(int OrderAmount, int DistanceKm, bool IsExpress)\> orders)

La funzione riceve una lista di ordini di una pasticceria e restituisce una nuova lista con il costo di consegna in Euro per ciascun ordine, nello stesso ordine, secondo queste regole:

> * Se OrderAmount \< 0 oppure DistanceKm \< 0 → il costo è \-1.0 (ordine non valido).  
> * Se OrderAmount \>= 50 → costo base 0.00€ (consegna standard gratuita).  
> * Altrimenti, il costo base dipende dalla distanza:  
  * DistanceKm \<= 5 → 3.00€.  
  * DistanceKm \<= 15 (e \> 5\) → 6.00€.  
  * DistanceKm \> 15 → 10.00€.  
> * Se l'ordine è valido e IsExpress \== true, si aggiunge un supplemento fisso di 4.00€ (anche quando il costo base è gratuito).

**Esempio:**

Input:  \[(60, 10, false), (30, 4, false), (25, 12, true), (55, 20, true), (-5, 3, false)\]  
Output: \[0.0, 3.0, 10.0, 4.0, \-1.0\]

 

## **Esercizio 2 (40 Punti) — Striscia Meteo Ideale**

Scrivi la funzione:

int FindLongestGoodWeatherStreak(List\<(int TempCelsius, bool IsRaining)\> forecast)

Data una lista cronologica di previsioni meteo giornaliere, un giorno è considerato **ideale per un'escursione** se e solo se:

> * Non piove (IsRaining \== false);  
> * La temperatura è compresa tra 18 e 28 gradi Celsius (inclusi).

La funzione deve restituire la lunghezza della **sequenza consecutiva più lunga** di giorni ideali. Se la lista è vuota o nessun giorno è ideale, restituisce 0\.  
**Esempio:**

Input:  \[(20, false), (25, false), (19, true), (22, false), (28, false), (18, false), (30, false)\]  
Output: 3  // giorni (22, false), (28, false), (18, false)

 

## **Esercizio 3 (35 Punti) — Report Sentieri Impegnativi**

Scrivi la funzione:

List\<string\> BuildHardTrailsReport(List\<string\> trailNames, List\<int\> elevationGainsMeters, List\<bool\> isOpen)

La funzione riceve tre liste parallele della stessa lunghezza e nello stesso ordine: i nomi dei sentieri di montagna, i rispettivi dislivelli positivi in metri e un flag booleano che indica se il sentiero è aperto. Deve restituire una lista di stringhe **nello stesso ordine delle liste in ingresso**:

> * Accoppiare ciascun sentiero con il proprio dislivello e stato di apertura;  
> * Selezionare solo i sentieri che sono **aperti** (isOpen \== true) e con dislivello \>= 600 metri;  
> * Classificare e formattare ciascun sentiero selezionato in base al dislivello:  
  * Se è \>= 1200 metri → "NomeSentiero \[EXPERT\] (+1250m)";  
  * Se è compreso tra 800 e 1199 metri → "NomeSentiero \[HARD\] (+900m)".  
  * Se è compreso tra 600 e 799 metri → “NomeSentiero \[OK\] (+600m)”

**Esempio:**

Input:  
  trailNames: \["Sentiero del Bosco", "Cresta Nord", "Passo Alto", "Val Verde", "Cima Bianca"\]  
  elevationGainsMeters: \[450, 1100, 800, 1250, 1400\]  
  isOpen: \[true, true, true, true, false\]

Output:  
  \["Cresta Nord \[HARD\] (+1100m)", "Passo Alto \[HARD\] (+800m)", "Val Verde \[EXPERT\] (+1250m)"\]