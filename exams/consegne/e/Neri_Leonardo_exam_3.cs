// List<(string,string,double,bool)> input = [(" nord ", "Standard", 50.0, false), ("Sud", "VIP", 100.0, true), ("Nord", "vip", 50.0, false), ("Est", "Standard", 40.0, false), ("EST", "Standard", -10.0, false), ("OVEST", "Standard", 123.0, false)];
// Dictionary<string, double> results = CalculateGateRevenues(input);

// foreach(var res in results){
//     Console.WriteLine("["+res.Key+", "+res.Value+"]");
// }




Dictionary<string, double> CalculateGateRevenues(List<(
    string Gate, 
    string TicketCategory, 
    double BasePrice, 
    bool IsCancelled)
    > tickets){

    List<(string Gate, double BasePrice)> filteredTickets = tickets
        .Where(x => !x.IsCancelled)
        .Where(x => x.BasePrice > 0)
        .Select(x=> {
            if(x.TicketCategory.Trim().ToUpper() == "VIP"){
                x.BasePrice *= 1.2;
            }
            return (x.Gate.Trim().ToUpper(), x.BasePrice);})
        .ToList();

    Dictionary<string, double> result = [];
    foreach(var (Gate, BasePrice) in filteredTickets){
        if (!result.ContainsKey(Gate)){
            result[Gate] = BasePrice;
        }else{
            result[Gate] += BasePrice;
        }
    }
    return result;
}