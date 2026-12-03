// List<(int, bool ,bool)> returns = [(0, false, false), (4, false, false), (8, false, true), (6, true, false), (-1, false, false), (5,false, false)];

// Console.WriteLine(String.Join(", ",CalculateLibraryFines(returns)));

// List<double> CalculateLibraryFines(List<(int DaysLate, bool IsRareBook, bool IsFirstOffense)> returns){
//     return returns.Select(x => CalculateFines(x.DaysLate, x.IsRareBook, x.IsFirstOffense)).ToList();
// }

double CalculateFines(int DaysLate, bool IsRareBook, bool IsFirstOffense){
    double result = 0.0;
    if(DaysLate < 0){
        return -1;
    }else if(DaysLate == 0){
        return 0.0;
    }else if(DaysLate <= 5){
        result = DaysLate * 0.5;
    }else{
        result = DaysLate - 2.5;
    }
    if (IsRareBook){
        result *= 2;
    }
    if (IsFirstOffense){
        result /= 2;
    }
    return result;
}