
Dictionary<int,int> res= ComputeMinimalChange(287);
foreach(var entry in res)
 {
 Console.WriteLine(entry.Key);
 Console.WriteLine(entry.Value);   
}


Dictionary<int, int> ComputeMinimalChange(int amountCents)
{   List<int> cents=[200, 100, 50, 20, 10, 5, 2, 1];
    Dictionary<int,int> result=[];
    if (amountCents <= 0)
    {
        return result;
    }
    //all'inizio numero è il parametro
    int num=amountCents;
    for(int i=0; i < cents.Count; i++)
    {   //se posso dividere con numero primo elemento della lista
        if (num / cents[i] > 0)
        {
            result[cents[i]]=num/cents[i];
        } 
        //metto come numero il resto della divisione(le cifre che rimangono) 
        num%=cents[i];
    } 
    return result;
}