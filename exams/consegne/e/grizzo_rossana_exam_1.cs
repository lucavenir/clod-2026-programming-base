
Console.WriteLine(String.Join("\n", CalculateLibraryFines([(0, false, false), (4, false, false), (8, false, true), (6, true, false), (-1, false, false)])));


List<double> CalculateLibraryFines(List<(int DaysLate, bool IsRareBook, bool IsFirstOffense)> returns)
{
    List<double> result = [];
    if (returns.Count == 0)
    {
        return result;
    }
    foreach ((int DaysLate, bool IsRareBook, bool IsFirstOffense) in returns)
    {   
        if (DaysLate < 0)
        {
            result.Add(-1.0);
        }
        else if (DaysLate == 0)
        {
            result.Add(0.0);
        }
        else if (DaysLate > 0)
        {
            double total;
            
            //calcolo prezzo totale se minore uguale a 5 gg o di più
            total = DaysLate <= 5?0.50 * DaysLate:0.50 * 5+(1.0 * (DaysLate - 5));
            
            //verifico se libro raro
            total=IsRareBook?total*2:total;

            // verifico se prima multa
            total=IsFirstOffense?total*0.5:total;

            result.Add(total);

        }

    }
    return result;
}