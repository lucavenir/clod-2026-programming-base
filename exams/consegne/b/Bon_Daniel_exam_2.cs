int startFloor = 1;
List <int> requestedFloors = [4, 4, 2, 5];

Console.WriteLine(CalculateElevatorEnergy(startFloor,requestedFloors));

int CalculateElevatorEnergy(int startFloor, List<int> requestedFloors)
{
    int somma =0;
    foreach(var element in requestedFloors)
    {
        if(startFloor!=element)
            somma += Elevator(startFloor,element,0);
        Console.WriteLine(somma);
        startFloor=element;
    }
    return somma;
}

int Elevator(int startFloor, int requestedFloors, int Energy)
{
    Energy=0;
    if(startFloor==requestedFloors){
        Energy+=2;
        return Energy;
    }
    if (startFloor < requestedFloors)
    {
        Energy+=3;
        startFloor++;
    }
    if (startFloor > requestedFloors)
    {
        Energy+=1;
        startFloor--;
    }

    return Energy + Elevator(startFloor,requestedFloors,Energy);
}