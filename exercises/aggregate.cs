List<int> statusCodes = [200, 404, 200, 500, 200, 404];

var countFrequencies = new Dictionary<int, int>();
foreach (var item in statusCodes)
{
    if (countFrequencies.ContainsKey(item))
    {
        countFrequencies[item] += 1;
    }
    else
    {
        countFrequencies[item] = 1;
    }
}
Console.WriteLine(String.Join(" ", countFrequencies));

var countFrequencies2 = statusCodes
    .GroupBy(x => x) // [200: [200,200,200], 404: [404,404]: 500: [500]]
                     // dire:
                     // - "come sono fatte le chiavi"
                     // - "come sono fatti i valori"
                     // del dizionario
    .ToDictionary(x => x.Key, x => x.Count())
    ;
Console.WriteLine(String.Join(" ", countFrequencies2));

List<int> fancyNumbers = [10, 2, 20, 3];

var fancySum = 0;
for (int i = 0; i < fancyNumbers.Count; i++)
{
    if (i % 2 == 0)
    {
        fancySum += fancyNumbers[i];
    }
}
Console.WriteLine(fancySum);

var fancySum2 = fancyNumbers
    .Where((item, i) => i % 2 == 0)
    // alternativa #1
    // .Aggregate(0, (sum, item) => sum + item)
    // alternativa #2
    .Sum()
    ;
Console.WriteLine(fancySum2);

List<string> names = ["Pippo", "Franco", "Piero", "Gigi"];

var count = 0;
foreach (var item in names)
{
    if (item.Length <= 4)
    {
        count++;
    }
}
Console.WriteLine(count);

var count2 = names
    // alternativa #1
    // .Where(item => item.Length <= 4)
    // .Aggregate(0, (count, item) => count + 1)
    // alternativa #2
    // .Where(item => item.Length <= 4)
    // .Count()
    // alternativa #3
    .Count(item => item.Length <= 4)
    ;

List<int> list = [-1, 5, 99, 43];

// take `list` and sum only its positive numbers
var sum = 0;
foreach (var item in list)
{
    if (item > 0)
    {
        sum += item;
    }
}
Console.WriteLine(sum);

var sum2 = list
    .Where(item => item > 0)
    .Aggregate(0, (sum, item) => sum + item)
    ;