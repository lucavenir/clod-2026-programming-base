List<(string Time, int SpeedKmh)> telemetry = [("09:00", 30), ("09:01", 28), ("09:02", 10), ("09:03", 25), ("09:04", 10)];

System.Console.WriteLine(string.Join(", ", DetectHardBrakings(telemetry)));

List<string> DetectHardBrakings(List<(string Time, int SpeedKmh)> telemetry)
{

    List<string> result = [];

    if (telemetry.Count < 2)
        return result;

    for (int i = 1; i < telemetry.Count; i++)
    {
        if (telemetry[i - 1].SpeedKmh - telemetry[i].SpeedKmh >= 15)
            result.Add(telemetry[i].Time);

    }

    return result;

}