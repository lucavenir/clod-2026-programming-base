

List<int> numbers = [-99, 42, 69, 0, 88, -1];
var resultSum = numbers
    .Where(element => element > 0)
    .Where(element => element % 2 == 0)
    .Aggregate(0, (sum, element) => sum + element)
    ;

int sumOfOnlyPositive(List<int> input)
{
    var sum = 0;
    foreach (var element in input)
    {
        if (element > 0 && element % 2 == 0)
        {
            sum += element;
        }
    }
    return sum;
}

List<int> ports2 = [0, 80, 4040, 65536];

List<string> MapPorts(List<int> input)
{
    List<string> result = [];
    foreach (var element in ports2)
    {
        if (IsCorrect(element))
        {
            result.Add("sì");
        }
        else
        {
            result.Add("no");
        }
    }
    return result;
}

string Transform(int port)
{
    if (port <= 0 || port >= 65536)
    {
        return "no";
    }
    else
    {
        return "sì";
    }
}


List<int> input = [-99, 0, 4, 5, -42, 67];
var onlyPos = input.Where(value => value > 0);

// esercizio 6: solo numeri positivi da `input`
// var onlyPos = Where(input, IsPositive);

// bool IsPositive(int value)
// {
//     return value > 0;
// }


// esercizio 16A: solo porte "corrette"
// da 1 a 65535
// var correctPorts = Where(ports, IsCorrect);

bool IsCorrect(int port)
{
    return port > 0 && port < 65536;
}

List<int> ports = [1, 80, 22, 4004, 69420];
var correctPorts = Where(ports, p => p > 0 && p < 65536);

List<string> ipAddresses = ["8.8.8.8"];
Where(ipAddresses, x => x.Length < 3);

List<bool> lols = [true, false, true];
Where(lols, x => x);

List<T> Where<T>(List<T> input, Func<T, bool> condition)
{
    List<int> result = [];
    foreach (var element in input)
    {
        if (condition(element))
        {
            result.Add(element);
        }
    }

    return result;
}

// var a = 4;
// var b = 6;

var mcd = Euclide(4, 6);

int Euclide(int a, int b)
{
    // TODO: implementa questa funzione
}

List<K> Select<T, K>(List<T> list, Func<T, K> mapping)
{
    var result = [];
    foreach (var element in list)
    {
        result.Add(mapping(element));
    }
    return result;
}
