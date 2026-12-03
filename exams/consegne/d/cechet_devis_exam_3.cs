List<string> DetectHardBrakings(List<(string Time, int SpeedKmh)> telemetry)
{
    var result = new List<string>();

    for (int i = 0; i < telemetry.Count - 1; i++)
    {
        if (telemetry[i].SpeedKmh - telemetry[i + 1].SpeedKmh >= 15)
        {
            result.Add(telemetry[i + 1].Time);
        }
    }

    return result;
}

/*
List<(string, int)> telemetry = [("09:00", 30), ("09:01", 28), ("09:02", 10), ("09:03", 25), ("09:04", 10)];
List<string> result = DetectHardBrakings(telemetry);

foreach (var element in result)
{
    Console.WriteLine(element);
}
*/