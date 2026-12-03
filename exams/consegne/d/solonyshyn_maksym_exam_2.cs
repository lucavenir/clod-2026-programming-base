namespace FundamentsOfPrograming;

public class solonyshyn_maksym_exam_2
{
    public static int CountRequiredBookBoxes(List<int> bookWeightsGrams, int maxBoxWeightGrams)
    {
        int count = 1, boxWeight = 0;
        if (maxBoxWeightGrams <= 0 || bookWeightsGrams.Any(book => book <= 0 || book > maxBoxWeightGrams)) return -1;
        else if (bookWeightsGrams.Count == 0) return 0;
        foreach (var book in bookWeightsGrams)
        {
            if (boxWeight + book > maxBoxWeightGrams)
            {
                boxWeight = 0;
                count++;
            }
            boxWeight += book;
        }
        return count;
    }
}