List<(int Age, bool IsStudent, bool IsWeekend)> Input = [(10, false, false), (22, true, true), (70, false, true), (-3, false, false)];

List<double> result = CalculateCinemaTicketPrices(Input);
Console.WriteLine(string.Join("\n" , result));

List<double> CalculateCinemaTicketPrices(List<(int Age, bool IsStudent, bool IsWeekend)> requests)
{
    List<double> result = [];
    foreach(var (Age, IsStudent, IsWeekend) in requests)
    {
        if (Age < 0)
        {
            result.Add(-1.0);
        }else if (Age<12)
        {
            result.Add(IsWeekend ? 5.0 +1.5 : 5.0);
        }else if(Age>= 65)
        {
            result.Add(IsWeekend ? 6.0 +1.5 : 6.0);
        }else if (IsStudent)
        {
            result.Add(IsWeekend ? 7.5 +1.5 : 7.5);
        }
        else
        {
            result.Add(IsWeekend ? 10.0 +1.5 : 10.0);
        }
    }
    return result;
}