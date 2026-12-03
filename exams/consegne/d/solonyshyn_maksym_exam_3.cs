namespace FundamentsOfPrograming;

public class solonyshyn_maksym_exam_3
{
    public static List<string> DetectHardBrakings(List<(string Time, int SpeedKmh)> telemetry)
    {
        List<string> history = new List<string>();
        var last = -1;
        foreach (var item in telemetry)
        {
            if(last - item.SpeedKmh >= 15 && last != -1)history.Add(item.Time);
            last = item.SpeedKmh;
        }
        return history.Count > 1 ? history : new List<string>();
    }

}