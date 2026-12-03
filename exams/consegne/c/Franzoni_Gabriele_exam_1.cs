List<(int OrderAmount, int DistanceKm, bool IsExpress)> Input = [(60, 10, false), (30, 4, false), (25, 12, true), (55, 20, true), (-5, 3, false)];

// output[0.0, 3.0, 10.0, 4.0, -1.0]


System.Console.WriteLine(string.Join(" | ", CalculateBakeryShippingCosts(Input)));





List<double> CalculateBakeryShippingCosts(List<(int OrderAmount, int DistanceKm, bool IsExpress)> orders)
{
    double minDistance = 3.00;
    double midDistance = 6.00;
    double maxDistance = 10.00;


    double delivery = 4.00;
    double error = -1.0;

    List<double> result = [];

    foreach (var (OrderAmount, DistanceKm, IsExpress) in orders)
    {
        if (OrderAmount < 0 || DistanceKm < 0)
        {
            result.Add(error);
            
        }

        double total = 0.0;

        if (OrderAmount < 50)
        {
            if (DistanceKm <= 5)
                total += minDistance;



            else if (DistanceKm <= 15)
                total += midDistance;


                    else
                total += maxDistance;
        }

        if (IsExpress)
        {
            total += delivery;
        }

        result.Add(total);
    }

    return result;
}
