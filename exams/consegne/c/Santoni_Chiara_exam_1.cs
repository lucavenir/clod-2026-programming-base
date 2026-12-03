List<double> CalculateBakeryShippingCosts(List<(int OrderAmount, int DistanceKm, bool IsExpress)> orders)
{
    List<double> result = [];
    foreach (var (OrderAmount, DistanceKm, IsExpress) in orders)
    {
        double costo = 0.0;
        if (OrderAmount < 0 || DistanceKm < 0)
        {
            costo = -1.00;
        }
        else
        {
            if(OrderAmount >= 50)
            {
                costo = 0.00;
            }
            else if (DistanceKm <= 5)
            {
                costo += 3.00;
            }
            else if (DistanceKm > 5 && DistanceKm <= 15)
            {
                costo += 6.00;
            }
            else
            {
                costo += 10.00;
            }
            if (IsExpress==true)
            {
                costo += 4.00;
            }
        }
        result.Add(costo);
    }
    return result;
}