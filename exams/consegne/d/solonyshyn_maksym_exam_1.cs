namespace FundamentsOfPrograming;

public class solonyshyn_maksym_exam_1
{
    public static List<string> EvaluateEspressoShots(List<(int Seconds, int GramsOut, int TempCelsius)> shots)
    {
        List<string> res = new List<string>();
        foreach (var item in shots)
        {
            if(item.Seconds <= 0 || item.GramsOut <= 0 || (item.TempCelsius < 70 || item.TempCelsius > 105))res.Add("INVALID");  
            else if(item.TempCelsius < 88 || item.TempCelsius > 96)res.Add("BAD_TEMP");
            else if(item.Seconds < 22 || item.GramsOut < 25)res.Add("UNDER_EXTRACTED");
            else if(item.Seconds > 32 || item.GramsOut > 45)res.Add("OVER_EXTRACTED");
            else res.Add("JUST PERFECT");
        }
        return res;
    }
}