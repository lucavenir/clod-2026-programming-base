Dictionary<string, int> ports = new Dictionary<string, int>();
Console.WriteLine(ports["HTTPS"]);

if (ports.ContainsKey("HTTPS"))  // *devo* controllare prima di far danni
{
    int p = ports["HTTPS"];
    Console.WriteLine(p); // "443"
}

