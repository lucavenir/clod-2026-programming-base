
List<string> trailNames = ["Sentiero del Bosco", "Cresta Nord", "Passo Alto", "Val Verde", "Cima Bianca"];
List<string>  elevationGainsMeter = [450, 1100, 800, 1250, 1400];
List<bool>  isOpen=  [true, true, true, true, false];

/*
Output:
["Cresta Nord [HARD] (+1100m)", "Passo Alto [HARD] (+800m)", "Val Verde [EXPERT] (+1250m)"]
*/

System.Console.WriteLine(string.Join("\n", BuildHardTrailsReport(trailNames)));




List<string> BuildHardTrailsReport(List<string> trailNames, List<int> elevationGainsMeters, List<bool> isOpen)
{
    // int EXPERT = 1250;
    // int HARD = 900;
    // int OK = 600;

    List<string> result = [];
    

    
    return result.Where(x => x.IsOpen == true)
                    .Add((trailNames,elevationGainsMeters))
                    .ToString();
        
}
