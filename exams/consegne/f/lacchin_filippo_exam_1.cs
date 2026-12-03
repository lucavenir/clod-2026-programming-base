List<(int, double, bool)> prova1 = [(25, 76.0, false)];
List<(int, double, bool)> prova2 = [(25, 33.9, false)];
List<(int, double, bool)> prova3 = [(25, 33.9, true)];
List<(int, double, bool)> prova4 = [(8, 10.0, false)];
var result = ClassifyCheeseBatches(prova1);
var result1 = ClassifyCheeseBatches(prova2);
var result2 = ClassifyCheeseBatches(prova3);
var result3 = ClassifyCheeseBatches(prova3);
Console.WriteLine(string.Join("\n", result));
Console.WriteLine(string.Join("\n", result1));
Console.WriteLine(string.Join("\n", result2));
Console.WriteLine(string.Join("\n", result3));

List<string> ClassifyCheeseBatches(List<(int AgingMonths, double HumidityPercent, bool HasDefects)> batches)
{
    List<string> result = [];

    foreach (var (AgingMonths, HumidityPercent, HasDefects) in batches)
    {
        if (AgingMonths < 0 || HumidityPercent < 0 || HumidityPercent > 100)

            result.Add("INVALID"); // return MAYBE?

        if (HasDefects == true)

            result.Add("REJECTED");

        if (AgingMonths >= 12)

            result.Add("STAGIONATO");

        if (AgingMonths >= 24 && (HumidityPercent >= 75.0 && HumidityPercent <= 85.0))

            result.Add("RISERVA");

        else result.Add("FRESCO");
    }
    return result;
}

