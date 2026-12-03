List <(int, bool,bool)> Input =  [(1, false, false), (4, true, false), (12, false, true), (-2, false, false)];

Console.WriteLine(string.Join("\n",CalculateParkingFees(Input)));

List<double> CalculateParkingFees(List<(int Hours, bool IsResident, bool IsElectric)> stays){
    
    List <double> output =[];
    double discount =0;
        foreach(var (Hours, IsResident, IsElectric) in stays)
    {
        if(Hours<0 || Hours==0)
            output.Add(Hours<0 ? -1.0 : 0.0);
        else
        {
            if(IsResident)
                discount=0.25;
            if(IsElectric)
                discount=0.5;
            if(Hours<=2)
                output.Add(Hours*2*(1-discount));
            else output.Add((4+(Hours-2)*1.5)<15 ? (4+(Hours-2)*1.5)*(1-discount) : 15.0*(1-discount));
        }
        discount=0;
    }

    return output;
}