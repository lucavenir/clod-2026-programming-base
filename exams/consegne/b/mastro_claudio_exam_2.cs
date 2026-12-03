int CalculateElevatorEnergy(int startFloor, List<int> requestedFloors)
{
    int energyUsed = 0;

    if (requestedFloors.Count == 0)
        return 0;

    foreach (var floor in requestedFloors)
    {
        if (startFloor == floor)
            energyUsed += 0;
        
        else if (startFloor < floor)
        {
            energyUsed += 2;
            for (int i = startFloor+1; i<=floor; i++)
            {
                energyUsed += 3;
            }
        }

        else if (startFloor > floor)
        {
            energyUsed += 2;
            for (int i = startFloor-1; i>=floor; i--)
            {
                energyUsed += 1;
            }
        }

        startFloor = floor;
    }

    return energyUsed;
}