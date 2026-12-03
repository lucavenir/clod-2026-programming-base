/*
Esercizio 2 (40 Punti) — Compressione di una Melodia

Un software musicale vuole comprimere una sequenza di note 
raggruppando esclusivamente le note consecutive uguali in coppie (Note, Count).
L'ordine originale della melodia deve essere preservato: 
se una nota ricompare più avanti dopo almeno una nota diversa, 
apre un nuovo blocco separato.
Il confronto tra note è esatto (case-sensitive).
Se la lista in input è vuota, restituisce una lista vuota.

Esempio:
Input:  ["DO", "DO", "DO", "RE", "MI", "MI", "DO"]
Output: [("DO", 3), ("RE", 1), ("MI", 2), ("DO", 1)]
*/

static List<(string Note, int Count)> CompressMelody(List<string> notes)
{
    var compressedNotes = new List<(string Note, int Count)>();
    if (notes.Count == 0)
    {
        return compressedNotes;
    }
    string currentNote = notes[0];
    int count = 1;
    for (int i = 1; i < notes.Count; i++)
    {
        if (notes[i] == currentNote)
        {
            count = count + 1;
        }
        else
        {
            compressedNotes.Add((currentNote, count));
            currentNote = notes[i];
            count = 1;
        }
    }
    return compressedNotes;
}