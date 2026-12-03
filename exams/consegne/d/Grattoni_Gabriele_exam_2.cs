List<int> bookWeightsGrams = [400, 500, 300, 600, 200];
int maxBoxWeightGrams = 1000;

System.Console.WriteLine(CountRequiredBookBoxes(bookWeightsGrams, maxBoxWeightGrams));


int CountRequiredBookBoxes(List<int> bookWeightsGrams, int maxBoxWeightGrams)
{
    if (bookWeightsGrams.Count == 0 && maxBoxWeightGrams > 0)
        return 0;
    if (maxBoxWeightGrams <= 0)
        return -1;

    int counter = 1;
    int packageSum = 0;

    foreach (var i in bookWeightsGrams)
    {

        if (i <= 0 || i > maxBoxWeightGrams)
            return -1;

        if (packageSum + i > maxBoxWeightGrams)
        {
            counter++;
            packageSum = 0;
            packageSum += i;

        }
        else
        {
            packageSum += i;
        }

    }



    return counter;

}