using System;
using System.Linq;
using System.Collections.Generic;


namespace Exam
{
    class Program
    {
       

      List<double> stays =[
        (1, false,false), 
      (4,true,false), 
      (12,false,true), 
      (-2,false,false)];

        CalculateParkingFees
        (List<(int Hours, bool IsResident, bool IsElectric)> stays)
        {
           double Maxcosto = 15.00;
            for( int i = 0; i = stays.Count; i++)
            {
                if(Hours < 0)
                {
                    Maxcosto =  Maxcosto - 16.00;
                }elseif(Hours == 0);
                {
                     Maxcosto = Maxcosto - 15.00;
                }
                foreach (int Hours in collection)
                {
                    if(Hours <= 2)
                    {
                        return Maxcosto - 4.00;
                    }else if(Hours > 2){
                        return Maxcosto + 1.50;
                    }
                }
                if( IsResident == true)
                {
                    return Maxcosto * 0.25;
                }else if(isEletric == true)
                {
                    return Maxcosto * 0.50;
                }
            }
            return stays;
            
        }

        

    }
}