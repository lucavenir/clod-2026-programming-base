
List<(int Age, bool IsStudent, bool IsWeekend)> richieste = 
[
    (10, false, false), 
    (22, true, true), 
    (70, false, true),
    (-3, false, false)
];

List<double> prezziFinali = CalculateCinemaTicketPrices(richieste);
Console.WriteLine(string.Join(", ", prezziFinali)); 

List<double> CalculateCinemaTicketPrices(List<(int Age, bool IsStudent, bool IsWeekend)> requests)
{
    
    List<Double> Prices = [];
    for (int i = 0; i < requests.Count; i++)
    {
      var TheRequest = requests[i];

      if (TheRequest.Age < 0)
      {
         Prices.Add(-1.0);
         
      }
       
      double price = 0;

        if(TheRequest.Age < 12)
        {
            price = 5.00;
        }
        else if (TheRequest.Age >=65)
        {
            price = 6.00 ;
        }
         else
        {
            if (TheRequest.IsStudent)
            {
                price = 7.50;
            }
            else
            {
                price = 10.00;
            }
        }
         if (TheRequest.IsWeekend)
        {
            price += 1.50;
        }

        Prices.Add(price);
    }
     return Prices;
}


    

    



// //Se Age < 0 → il prezzo è -1.0 (richiesta non valida).
// Se Age < 12 → prezzo base 5.00€.
// Se Age >= 65 → prezzo base 6.00€.
// In tutti gli altri casi (12 <= Age < 65): prezzo base 7.50€ se IsStudent == true, altrimenti 10.00€.
// Se la richiesta è valida (Age >= 0) e IsWeekend == true, si aggiunge un supplemento fisso di 1.50€ al prezzo base.
// Esempio:
