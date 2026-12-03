List<double> CalculateParkingFees(List<(int Hours, bool IsResident, bool IsElectric)> stays)
{
    List<double> result = [];
    double costoTemp = 0;

    foreach (var (Hours, IsResident, IsElectric) in stays)
    {
        if (Hours < 0)
        {
            costoTemp = -1;
        }

        else if (Hours == 0)
        {
            costoTemp = 0;
        }

        else if (Hours > 0 && Hours <= 2)
        {
            costoTemp = Hours*2;
        } 
        else if (Hours > 2)
        {
            costoTemp = 4.0 + ((Hours - 2) * 1.5);
        }

        if (costoTemp > 15.0)
        {
            costoTemp = 15.0;
        }

        if (IsElectric)
        {
            costoTemp *= 0.5;
        } else if (IsResident)
        {
            costoTemp *= 0.75;
        }

        result.Add(costoTemp);
    }

    return result;
}