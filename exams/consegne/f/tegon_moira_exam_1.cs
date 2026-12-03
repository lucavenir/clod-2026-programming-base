// TEST
// empty list:     [] OK
Console.WriteLine(ClassifyCheeseBatches([]));

// non-empty list:    OK
List<(int, double, bool)> input =  [
    (30, 80.0, false),
    (18, 70.0, false),
    (6,  82.0, false),
    (28, 80.0, true),
    (-2, 80.0, false)
    ];
Console.WriteLine(string.Join(", ", ClassifyCheeseBatches(input)));


// IMPLEMENTATION
List<string> ClassifyCheeseBatches(List<(int AgingMonths, double HumidityPercent, bool HasDefects)> batches)
{
    List<string> result = [];

    foreach(var (AgingMonths, HumidityPercent, HasDefects) in batches)
    {
        if( AgingMonths < 0 || HumidityPercent < 0 || HumidityPercent > 100 ) result.Add("INVALID");
        else if (HasDefects == true) result.Add("REJECTED");
        else if (AgingMonths >= 24 && HumidityPercent >= 75.0 && HumidityPercent <= 85.0) result.Add("RISERVA");
        else if(AgingMonths >= 12) result.Add("STAGIONATO");
        else result.Add("FRESCO");
    }

    return result;
}