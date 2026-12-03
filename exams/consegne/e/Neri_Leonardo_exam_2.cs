// Dictionary<int, int> results = [];
// results = ComputeMinimalChange(433);

// foreach(var res in results){
//     Console.WriteLine("["+res.Key+", "+res.Value+"]");
// }

Dictionary<int, int> ComputeMinimalChange(int amountCents){
    Dictionary<int,int> result = [];
    List<int> coins = [200,100,50,20,10,5,2,1];
    int currentCents = amountCents;
    while (currentCents>0){
        foreach(var coin in coins){
            if(currentCents >= coin){
                if (!result.ContainsKey(coin)){
                    result[coin] = 0;
                }
                result[coin]++;
                currentCents -= coin;
                break;
            }else{
                coins.Where(x=>x!=coin);   
            }
        }
    }
    return result;
}