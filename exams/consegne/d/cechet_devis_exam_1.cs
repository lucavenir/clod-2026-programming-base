List<string> EvaluateEspressoShots(List<(int Seconds, int GramsOut, int TempCelsius)> shots)
{
    var result = new List<string>();

    foreach (var (Seconds, GramsOut, TempCelsius) in shots)
    {
        if (Seconds <= 0 || GramsOut <= 0 || TempCelsius < 70 || TempCelsius > 105)
        {
            result.Add("INVALID");
        } else if (TempCelsius < 88 || TempCelsius > 96)
        {
            result.Add("BAD_TEMP");
        } else if (Seconds < 22 || GramsOut < 25)
        {
            result.Add("UNDER_EXTRACTED");
        } else if (Seconds > 32 || GramsOut > 45)
        {
            result.Add("OVER_EXTRACTED");
        } else
        {
            result.Add("JUST PERFECT");
        }
    }

    return result;
}

/*
List<(int, int, int)> shots = [(27, 36, 93), (18, 30, 92), (35, 40, 91), (26, 35, 84), (0, 30, 92)];
List<string> result = EvaluateEspressoShots(shots);

foreach (var element in result)
{
    Console.WriteLine(element);
}
*/