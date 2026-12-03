int CountRequiredBookBoxes(List<int> bookWeightsGrams, int maxBoxWeightGrams)
{
    int boxes = 0;
    int gramsPerBox = 0;

    if (maxBoxWeightGrams <= 0) //Se la scatola regge 0 o meno grammi, restituisce -1
    {
        return -1;
    }

    if (bookWeightsGrams.Count == 0) //Se la lista è vuota, restituisce 0
    {
        return 0;
    }

    for (int i = 0; i < bookWeightsGrams.Count; i++)
    {
        if (bookWeightsGrams[i] <= 0 || bookWeightsGrams[i] > maxBoxWeightGrams) //Se il libro pesa 0 o meno grammi, oppure più di quanti ne possa contenere la scatola, restituisce -1
        {
            return -1;
        } else if (bookWeightsGrams.Count == 1) //Se c'è solo un libro, restituisce una sola box
        {
            return 1;
        } else if ((gramsPerBox + bookWeightsGrams[i]) < maxBoxWeightGrams) //Se il peso dei libri sommati è minore di quello che può contenere la scatola, somma il peso dei libri
        {
            gramsPerBox += bookWeightsGrams[i];
        } else //Se il peso dei libri sommati è maggiore o uguale, "chiude" la scatola e ne "apre" una nuova, azzera il contatore del peso della scatola (vecchia), e torna al'elemento precedente (se non siamo al primo elemento), perché sennò nella nuova scatola verrebbe perso il primo elemento da inserirci
        {
            boxes++;
            gramsPerBox = 0;

            if (i > 0)
            {
                i--;
            }
        }

        if (i == bookWeightsGrams.Count - 1 && gramsPerBox == 0) //Se all'ultimo elemento (vale solo quando c'è più di un elemento) il peso dei libri contenuti in una scatola è appena stato azzerato, "chiudi" la scatola
        {
            boxes++;
        }
    }

    return boxes;
}

/*
List<int> bookWeightsGrams = [400, 500, 300, 600, 200];
int maxBoxWeightGrams = 1000;
int result = CountRequiredBookBoxes(bookWeightsGrams, maxBoxWeightGrams);

Console.WriteLine(result);
*/