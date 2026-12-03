List<(int Age, bool IsStudent, bool IsWeekend)> requests =[(10, false, false), (22, true, true), (70, false, true), (-3, false, false)];

List<double> result = CalculateCinemaTicketPrices(requests);
Console.WriteLine(string.Join("\n", result));

List<double> CalculateCinemaTicketPrices(List<(int Age, bool IsStudent, bool IsWeekend)> requests)
{
    List<double> result = [];
    foreach (var (age, isStudent, isWeekend) in requests)
    {
        if (age < 0)
        {
            result.Add(-1.0);
        }
        else if (age < 12)
        {
            result.Add(isWeekend ? 6.50 : 5.00);
        }
        else if (age >= 65)
        {
            result.Add(isWeekend ? 7.50 : 6.00);
        }
        else if (isStudent)
        {
            result.Add(isWeekend ? 9.50 : 8.00);
        }
        else
        {
            result.Add(isWeekend ? 11.50 : 10.00);
        }
    }
    return result;
}