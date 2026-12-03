# **Fondamenti di Programmazione (C\#) — Esame Finale: Traccia D**

## **Istruzioni e Consegna**

> * Implementa ciascuna funzione richiesta rispettando **tassativamente** il nome della funzione, i parametri e il tipo di ritorno indicati in C\# (penale: **\-5 punti** per ogni firma non conforme).  
> * Puoi scrivere eventuali funzioni di supporto nello stesso file dell'esercizio.  
> * Invia **3 file separati** all'indirizzo **luca.venir@itsaltoadriatico.it**, **RISPONDENDO ALLA MAIL CHE VI È ARRIVATA CON IL TESTO DELL'ESAME**:  
  * cognome\_nome\_exam\_1.cs  
  * cognome\_nome\_exam\_2.cs  
  * cognome\_nome\_exam\_3.cs

(Penale: **\-3 punti** se i file consegnati non rispettano queste indicazioni).

## **Esercizio 1 (25 Punti) — Controllo Qualità Caffè**

Scrivi la funzione:

List\<string\> EvaluateEspressoShots(List\<(int Seconds, int GramsOut, int TempCelsius)\> shots)

La funzione riceve una lista di estrazioni di caffè espresso e restituisce una nuova lista di etichette di valutazione, nello stesso ordine, applicando le seguenti regole **in ordine di priorità**:

> * Se Seconds \<= 0 oppure GramsOut \<= 0 oppure TempCelsius \< 70 oppure TempCelsius \> 105 → "INVALID".  
> * Se TempCelsius \< 88 oppure TempCelsius \> 96 → "BAD\_TEMP".  
> * Se Seconds \< 22 oppure GramsOut \< 25 → "UNDER\_EXTRACTED".  
> * Se Seconds \> 32 oppure GramsOut \> 45 → "OVER\_EXTRACTED".  
> * In tutti gli altri casi → "JUST PERFECT".

**Esempio:**

Input:  \[(27, 36, 93), (18, 30, 92), (35, 40, 91), (26, 35, 84), (0, 30, 92)\]  
Output: \["JUST PERFECT", "UNDER\_EXTRACTED", "OVER\_EXTRACTED", "BAD\_TEMP", "INVALID"\]

 

## **Esercizio 2 (40 Punti) — Imballaggio Libri in Scatole**

Scrivi la funzione:

int CountRequiredBookBoxes(List\<int\> bookWeightsGrams, int maxBoxWeightGrams)

Una libreria deve imballare dei libri in scatole che reggono ciascuna al massimo maxBoxWeightGrams grammi. I libri vanno inseriti **rigorosamente nell'ordine in cui compaiono nella lista**:

> * Finché il libro corrente entra nella scatola aperta senza superare maxBoxWeightGrams, lo inserisci nella scatola attuale.  
> * Se il libro corrente non ci sta, chiudi la scatola attuale, ne apri una nuova e vi inserisci il libro.  
> * Se maxBoxWeightGrams \<= 0 oppure esiste almeno un libro con peso \<= 0 o peso \> maxBoxWeightGrams, restituisce \-1.  
> * Se bookWeightsGrams è vuota (e maxBoxWeightGrams \> 0), restituisce 0\.

**Esempio:**

Input:  bookWeightsGrams \= \[400, 500, 300, 600, 200\], maxBoxWeightGrams \= 1000  
// Scatola 1: \[400, 500\] \= 900g \| Scatola 2: \[300, 600\] \= 900g \| Scatola 3: \[200\] \= 200g  
Output: 3

 

## **Esercizio 3 (35 Punti) — Rilevamento Frenate Brusche**

Scrivi la funzione:

List\<string\> DetectHardBrakings(List\<(string Time, int SpeedKmh)\> telemetry)

Un ciclocomputer registra ogni minuto l'orario e la velocità in km/h. Una **frenata brusca** si verifica quando la velocità di una rilevazione diminuisce di **almeno 15 km/h** rispetto alla rilevazione immediatamente precedente (ovvero precedente \- corrente \>= 15).

> * La funzione restituisce la lista di tutti gli orari (Time) in cui si è verificata una frenata brusca, in ordine cronologico.  
> * Se la lista ha meno di 2 rilevazioni o non ci sono frenate brusche, restituisce una lista vuota.

**Esempio:**

Input:  \[("09:00", 30), ("09:01", 28), ("09:02", 10), ("09:03", 25), ("09:04", 10)\]  
Output: \["09:02", "09:04"\]