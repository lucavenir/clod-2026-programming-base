

Dictionary<string, double> res=CalculateGateRevenues([(" nord ", "Standard", 50.0, false), ("Sud", "VIP", 100.0, true), ("Nord", "vip", 50.0, false), ("Est", "Standard", 40.0, false), ("EST", "Standard", -10.0, false)]);
foreach(var entry in res)
{
    Console.WriteLine(entry.Key +": "+entry.Value);
}



Dictionary<string, double> CalculateGateRevenues(List<(string Gate, string TicketCategory, double BasePrice, bool IsCancelled)> tickets)
{   //filtro tenendo solo i validi e rimappo facendo le trasformazioni necessarie
    //...faccio trim e to upper anche su category per evitare problemi se utente passa con formato sbagliato 
    List<(string Gate, string TicketCategory, double BasePrice)> filtered=tickets.Where(x=>!x.IsCancelled)
                                                                                                   .Where(x => x.BasePrice > 0)
                                                                                                   .Select(x => 
                                                                                                   (
                                                                                                    Gate:x.Gate.Trim().ToUpper(),
                                                                                                    TicketCategory:x.TicketCategory.Trim().ToUpper(),
                                                                                                    x.BasePrice)).ToList();
    return filtered.GroupBy(x=>x.Gate)
                   .ToDictionary(x=>x.Key,x=>x.Sum(x=>x.TicketCategory=="VIP"?x.BasePrice*1.20:x.BasePrice));

}