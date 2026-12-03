/*La funzione riceve tre liste parallele della stessa lunghezza e nello stesso ordine: i nomi dei sentieri di montagna, 
i rispettivi dislivelli positivi in metri e un flag booleano che indica se il sentiero è aperto. 
Deve restituire una lista di stringhe nello stesso ordine delle liste in ingresso:
Accoppiare ciascun sentiero con il proprio dislivello e stato di apertura;
Selezionare solo i sentieri che sono aperti (isOpen == true) e con dislivello >= 600 metri;
Classificare e formattare ciascun sentiero selezionato in base al dislivello:
Se è >= 1200 metri → "NomeSentiero [EXPERT] (+1250m)";
Se è compreso tra 800 e 1199 metri → "NomeSentiero [HARD] (+900m)".
Se è compreso tra 600 e 799 metri → “NomeSentiero [OK] (+600)”
Input:
  trailNames: ["Sentiero del Bosco", "Cresta Nord", "Passo Alto", "Val Verde", "Cima Bianca"]
  elevationGainsMeters: [450, 1100, 800, 1250, 1400]
  isOpen: [true, true, true, true, false]

Output:
  ["Cresta Nord [HARD] (+1100m)", "Passo Alto [HARD] (+800m)", "Val Verde [EXPERT] (+1250m)"]

*/

//che fatica

List<string> trailNames = ["Sentiero del Bosco", "Cresta Nord", "Passo Alto", "Val Verde", "Cima Bianca"];
List<int> elevationGainsMeters = [450, 1100, 800, 1250, 1400];
List<bool> isOpen = [true, true, true, true, false];

Console.WriteLine(String.Join("\n", BuildHardTrailsReport(trailNames, elevationGainsMeters, isOpen)));

List<string> BuildHardTrailsReport(List<string> trailNames, List<int> elevationGainsMeters, List<bool> isOpen)
{
  List<string> result = [];
  for (var i = 0; i < trailNames.Count; i++)
  {
    if (elevationGainsMeters[i] >= 600 && isOpen[i] == true)
    {
      if (elevationGainsMeters[i] >= 1200)
      {
        result.Add($"{trailNames[i]} [{"EXPERT"}] ({elevationGainsMeters[i]}))");
      }
      else if (elevationGainsMeters[i] >= 800 && elevationGainsMeters[i] <= 1199)
      {
        result.Add($"{trailNames[i]} [{"HARD"}] ({elevationGainsMeters[i]}))");
      }
      else
      {
        result.Add($"{trailNames[i]} [{"OK"}] ({elevationGainsMeters[i]}))");
      }
    }
  }
  return result;
}

//DOVREBBE FUNZIONARE