
List<double> result = CalculateBakeryShippingCosts([(60, 10, false), (30, 4, false), (25, 12, true), (55, 20, true), (-5, 3, false)]);
Console.WriteLine(string.Join(",",result));

List<double> CalculateBakeryShippingCosts(List<(int OrderAmount,int DistanceKm,bool IsExpress)> orders)
{
    List<double> result=[];
    
    foreach(var (OrderAmount,DistanceKm,IsExpress) in orders)
    {
         if(OrderAmount>=50)
        {
            result.Add(0.0);
        }
        if(DistanceKm <= 5 )
        {
            result.Add(3.00);
        }
        if(DistanceKm<=15 && DistanceKm>5)
        {
            result.Add(6.0);
        }
        if(DistanceKm>15)
        {
            result.Add(10.0);
        }
        if(IsExpress==true)
        {
            result.Add(4.0);
        }
        else
        {
            
        
         if(OrderAmount<0 || DistanceKm<0)
            {
                result.Add(-1.0);
            }
        }
        
        
    }
    return result;
}



