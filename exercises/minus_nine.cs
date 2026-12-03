List<string> requestDelNonno = [
    "  /API/Users ",
    "/home",
    " /api/Orders  ",
    "  /Admin/Panel",
];

var normalized = Normalize(requestDelNonno);
Console.WriteLine(String.Join("\n", (normalized)));

var normalized2 = requestDelNonno
    .Select(element => element.Trim())
    .Select(element => element.ToLower())
    ;

var apiOnly = ApiOnly(requestDelNonno);

var apiOnly2 = requestDelNonno
    .Select(element => element.Trim())
    .Select(element => element.ToLower())
    .Where(element => element.StartsWith("/api"))
    ;

List<string> Normalize(List<string> input)
{
    List<string> result = [];
    foreach (var element in input)
    {
        result.Add(element.Trim().ToLower());
    }
    return result;
}

List<string> ApiOnly(List<string> input)
{
    List<string> result = [];
    foreach (string element in Normalize(input))
    {
        if (element.StartsWith("/api"))
        {
            result.Add(element);
        }
    }
    return result;
}