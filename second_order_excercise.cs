var qualcosa = new Dictionary<int, bool>();
qualcosa[80] = true;
qualcosa[8080] = true;
qualcosa[0] = false;
qualcosa[65536] = false;

Console.WriteLine("stampo tutto prima di filtrare");
foreach (var item in qualcosa)
{
    Console.WriteLine(item.Key);
}

var qualcosaMaNonTroppo = qualcosa.Where(item => item.Key < 1000);
Console.WriteLine("stampo tutto il filtrato");
foreach (var item in qualcosaMaNonTroppo)
{
    Console.WriteLine(item.Key);
}
