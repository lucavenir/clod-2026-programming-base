# **Fondamenti di Programmazione (C\#) — Esame Finale: Traccia B**

## **Istruzioni e Consegna**

> * Implementa ciascuna funzione richiesta rispettando **tassativamente** il nome della funzione, i parametri e il tipo di ritorno indicati in C\# (penale: **\-5 punti** per ogni firma non conforme).  
> * Puoi scrivere eventuali funzioni di supporto nello stesso file dell'esercizio.  
> * Invia **3 file separati** all'indirizzo **luca.venir@itsaltoadriatico.it**, **RISPONDENDO ALLA MAIL CHE VI È ARRIVATA CON IL TESTO DELL'ESAME**:  
  * cognome\_nome\_exam\_1.cs  
  * cognome\_nome\_exam\_2.cs  
  * cognome\_nome\_exam\_3.cs

(Penale: **\-3 punti** se i file consegnati non rispettano queste indicazioni).

## **Esercizio 1 (25 Punti) — Tariffa Parcheggio**

Scrivi la funzione:

List\<double\> CalculateParkingFees(List\<(int Hours, bool IsResident, bool IsElectric)\> stays)

La funzione riceve una lista di soste in un parcheggio comunale e restituisce una nuova lista con il costo in Euro per ciascuna sosta, nello stesso ordine, secondo queste regole:

> * Se Hours \< 0 → il costo è \-1.0 (che significa “dato non valido”).  
> * Se Hours \== 0 → il costo è 0.0.  
> * Prime 2 ore: 2.00€/ora.  
> * Oltre le 2 ore: le prime 2 ore costano 4.00€ **complessivi**, *più* 1.50€ per ogni ora successiva.  
> * Tetto massimo giornaliero: il costo base (**prima degli sconti**) non supera mai 15.00€.  
> * Sconti (non cumulabili, su soste valide): se IsElectric \== true si applica uno sconto del 50%; altrimenti, se IsResident \== true, si applica uno sconto del 25%.

**Esempio:**

Input:  \[(1, false, false), (4, true, false), (12, false, true), (-2, false, false)\]  
Output: \[2.0, 5.25, 7.5, \-1.0\]

 

## **Esercizio 2 (40 Punti) — Consumo Energetico**

Scrivi la funzione:

int CalculateElevatorEnergy(int startFloor, List\<int\> requestedFloors)

Un ascensore parte dal piano startFloor e serve nell'ordine esatto tutte le chiamate presenti in requestedFloors. Calcola e restituisce l'energia totale consumata secondo queste regole:

> * Salire costa **3 unità** di energia per ogni piano percorso.  
> * Scendere costa **1 unità** di energia per ogni piano percorso.  
> * Ogni volta che l'ascensore si sposta verso un piano **diverso** da quello attuale, l'apertura/chiusura delle porte consuma **2 unità** extra (conteggiate una volta sola).  
> * Se il piano richiesto coincide con il piano attuale, l'ascensore resta fermo e consuma 0\.  
> * Se requestedFloors è vuota, restituisce 0\.

**Esempio:**

Input:  startFloor \= 1, requestedFloors \= \[4, 4, 2, 5\]  
// 1 \-\> 4: 3\*3 \+ 2 \= 11 \| 4 \-\> 4: 0 \| 4 \-\> 2: 2\*1 \+ 2 \= 4 \| 2 \-\> 5: 3\*3 \+ 2 \= 11  
Output: 26

 

## **Esercizio 3 (35 Punti) — Catalogo Vinili per Genere**

Scrivi la funzione:

Dictionary\<string, List\<string\>\> GroupAvailableVinylsByGenre(List\<(string Title, string Genre, int Stock)\> catalog)

Dato il catalogo di un negozio di dischi, restituisce un dizionario che associa a ciascun genere la lista dei vinili disponibili in negozio, **mantenendo l'ordine in cui compaiono nel catalogo**:

> * Vanno considerati solo i vinili con Stock \> 0\.  
> * Le chiavi del dizionario (Genre) vanno pulite dagli spazi iniziali/finali e normalizzate interamente in **MAIUSCOLO** (es. " jazz " e "Jazz" vanno raggruppati sotto "JAZZ").  
> * Il titolo di ciascun vinile va pulito dagli spazi iniziali/finali (.Trim()) e formattato indicando la disponibilità:  
  * Se Stock \== 1 → formato "Titolo \[ULTIMA COPIA\]";  
  * Se Stock \> 1 → formato (ESEMPIO) "Titolo (3 copie)"  
> * I generi senza alcun vinile disponibile non devono comparire nel dizionario.

**Esempio:**

Input:  \[("  Kind of Blue ", "jazz", 3), ("Abbey Road", "Rock", 0), ("Dark Side", " rock ", 2), ("A Love Supreme", "JAZZ", 1)\]  
Output: { "JAZZ": \["Kind of Blue (3 copie)", "A Love Supreme \[ULTIMA COPIA\]"\], "ROCK": \["Dark Side (2 copie)"\] }