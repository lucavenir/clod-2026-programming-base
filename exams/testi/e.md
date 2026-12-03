# **Fondamenti di Programmazione (C\#) — Esame Finale: Traccia E**

## **Istruzioni e Consegna**

> * Implementa ciascuna funzione richiesta rispettando **tassativamente** il nome della funzione, i parametri e il tipo di ritorno indicati in C\# (penale: **\-5 punti** per ogni firma non conforme).  
> * Puoi scrivere eventuali funzioni di supporto nello stesso file dell'esercizio.  
> * Invia **3 file separati** all'indirizzo **luca.venir@itsaltoadriatico.it**, **RISPONDENDO ALLA MAIL CHE VI È ARRIVATA CON IL TESTO DELL'ESAME**:  
  * cognome\_nome\_exam\_1.cs  
  * cognome\_nome\_exam\_2.cs  
  * cognome\_nome\_exam\_3.cs

(Penale: **\-3 punti** se i file consegnati non rispettano queste indicazioni).

## **Esercizio 1 (25 Punti) — Multe Biblioteca Civica**

Scrivi la funzione:

List\<double\> CalculateLibraryFines(List\<(int DaysLate, bool IsRareBook, bool IsFirstOffense)\> returns)

La funzione riceve una lista di restituzioni di libri e restituisce una nuova lista con la multa in Euro per ciascuna restituzione, nello stesso ordine, secondo queste regole:

> * Se DaysLate \< 0 → la multa è \-1.0 (dato non valido).  
> * Se DaysLate \== 0 → la multa è 0.0.  
> * Calcolo base per i giorni di ritardo:  
  * Fino a 5 giorni compresi: 0.50€/giorno.  
  * Oltre 5 giorni: primi 5 giorni a 0.50€/giorno (2.50€), più 1.00€ per ogni giorno oltre il 5°.  
> * Modificatori (non cumulabili, su restituzioni valide): se IsRareBook \== true la multa base raddoppia (\* 2); altrimenti, se IsFirstOffense \== true, la multa base si dimezza (\* 0.5).

**Esempio:**

Input:  \[(0, false, false), (4, false, false), (8, false, true), (6, true, false), (-1, false, false)\]  
Output: \[0.0, 2.0, 2.75, 7.0, \-1.0\]

 

## **Esercizio 2 (40 Punti) — Resto Minimo in Monete**

Scrivi la funzione:

Dictionary\<int, int\> ComputeMinimalChange(int amountCents)

Un distributore automatico di caffè deve erogare un resto pari ad amountCents centesimi usando il **minor numero possibile di monete**. I tagli di monete disponibili (in centesimi) sono: 200, 100, 50, 20, 10, 5, 2, 1 (in quantità illimitata).

> * La funzione restituisce un dizionario dove la chiave è il taglio della moneta e il valore è il numero di monete erogate di quel taglio.  
> * Nel dizionario devono comparire **solo i tagli effettivamente utilizzati** (quantità \> 0).  
> * Se amountCents \<= 0, restituisce un dizionario vuoto.

**Esempio:**

Input:  287  
Output: { 200: 1, 50: 1, 20: 1, 10: 1, 5: 1, 2: 1 }

 

## **Esercizio 3 (35 Punti) — Incassi Biglietteria per Varco**

Scrivi la funzione:

Dictionary\<string, double\> CalculateGateRevenues(List\<(string Gate, string TicketCategory, double BasePrice, bool IsCancelled)\> tickets)

Dato l'elenco dei biglietti registrati ai varchi di un concerto, calcola e restituisce un dizionario che associa a ciascun varco (Gate) l'incasso totale raccolto:

> * I biglietti con IsCancelled \== true oppure BasePrice \<= 0 devono essere ignorati.  
> * Il nome del varco (Gate) va pulito dagli spazi iniziali/finali (.Trim()) e convertito interamente in **MAIUSCOLO** (es. " nord " e "Nord" vanno sommati sotto "NORD").  
> * Sul prezzo effettivo di ciascun biglietto valido si applica una maggiorazione in base a TicketCategory (ignorando maiuscole/minuscole):  
  * Se TicketCategory è "VIP" → il prezzo effettivo è BasePrice \* 1.20 (+20% diritti prevendita);  
  * In tutti gli altri casi → il prezzo effettivo è BasePrice.  
> * I varchi senza alcun biglietto valido non devono comparire nel dizionario restituito.

**Esempio:**

Input:  \[(" nord ", "Standard", 50.0, false), ("Sud", "VIP", 100.0, true), ("Nord", "vip", 50.0, false), ("Est", "Standard", 40.0, false), ("EST", "Standard", \-10.0, false)\]  
Output: { "NORD": 110.0, "EST": 40.0 }