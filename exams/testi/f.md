# **Fondamenti di Programmazione (C\#) — Esame Finale: Traccia F**

## **Istruzioni e Consegna**

> * Implementa ciascuna funzione richiesta rispettando **tassativamente** il nome della funzione, i parametri e il tipo di ritorno indicati in C\# (penale: **\-5 punti** per ogni firma non conforme).  
> * Puoi scrivere eventuali funzioni di supporto nello stesso file dell'esercizio.  
> * Invia **3 file separati** all'indirizzo **luca.venir@itsaltoadriatico.it**, **RISPONDENDO ALLA MAIL CHE VI È ARRIVATA CON IL TESTO DELL'ESAME**:  
  * cognome\_nome\_exam\_1.cs  
  * cognome\_nome\_exam\_2.cs  
  * cognome\_nome\_exam\_3.cs

(Penale: **\-3 punti** se i file consegnati non rispettano queste indicazioni).

## **Esercizio 1 (25 Punti) — Stagionatura Formaggi**

Scrivi la funzione:

List\<string\> ClassifyCheeseBatches(List\<(int AgingMonths, double HumidityPercent, bool HasDefects)\> batches)

La funzione riceve una lista di lotti di formaggio di un caseificio e restituisce una nuova lista con la categoria assegnata a ciascun lotto, nello stesso ordine, applicando le seguenti regole **in ordine di priorità**:

> * Se AgingMonths \< 0 oppure HumidityPercent \< 0 oppure HumidityPercent \> 100 → "INVALID".  
> * Se HasDefects \== true → "REJECTED".  
> * Se AgingMonths \>= 24 e HumidityPercent è compresa tra 75.0 e 85.0 (inclusi) → "RISERVA".  
> * Se AgingMonths \>= 12 → "STAGIONATO".  
> * In tutti gli altri casi → "FRESCO".

**Esempio:**

Input:  \[(30, 80.0, false), (18, 70.0, false), (6, 82.0, false), (28, 80.0, true), (-2, 80.0, false)\]  
Output: \["RISERVA", "STAGIONATO", "FRESCO", "REJECTED", "INVALID"\]

 

## **Esercizio 2 (40 Punti) — Serbatoio dell'Orto**

Scrivi la funzione:

int SimulateWaterTank(int capacityLiters, int initialLiters, List\<int\> dailyChanges)

Un serbatoio per l'irrigazione dell'orto ha una capacità massima di capacityLiters litri e parte con initialLiters litri d'acqua (assumi 0 \<= initialLiters \<= capacityLiters). Ogni giorno subisce una variazione indicata in dailyChanges (positiva per pioggia, negativa per irrigazione):

> * Ad ogni giorno si somma la variazione al livello corrente del serbatoio.  
> * Se il livello supera capacityLiters, l'acqua in eccesso **trabocca e viene sprecata**, mentre il livello del serbatoio si ferma a capacityLiters.  
> * Se il livello scende sotto 0, il serbatoio si svuota completamente e il livello resta a 0\.

La funzione deve restituire il **totale complessivo di litri sprecati per traboccamento** al termine della simulazione. Se dailyChanges è vuota, restituisce 0\.  
**Esempio:**

Input:  capacityLiters \= 100, initialLiters \= 60, dailyChanges \= \[50, \-30, 40, \-90, 20\]  
// G1: 60+50=110 (livello 100, spreco 10\) \| G2: 70 \| G3: 70+40=110 (livello 100, spreco 10\) \| G4: 10 \| G5: 30  
Output: 20

 

## **Esercizio 3 (35 Punti) — Allerta Scorte Libreria**

Scrivi la funzione:

Dictionary\<string, double\> FindLowStockBooks(Dictionary\<string, (int CurrentCopies, int MaxCopies)\> inventory)

La funzione riceve un dizionario che associa a ciascun titolo di libro le sue copie attuali e la capienza massima a scaffale (CurrentCopies, MaxCopies). Deve restituire un nuovo dizionario Dictionary\<string, double\> che:

> * Contiene solo i libri la cui giacenza attuale è **minore o uguale al 25%** di MaxCopies;  
> * Associa a ciascun libro selezionato la sua percentuale di scorta residua (es. 20.0 per il 20%);  
> * Ignora eventuali voci con MaxCopies \<= 0\.

**Esempio:**

Input:  { "Il Nome della Rosa": (4, 20), "Dune": (15, 20), "1984": (5, 20), "Guida Galattica": (0, 10\) }  
Output: { "Il Nome della Rosa": 20.0, "1984": 25.0, "Guida Galattica": 0.0 }