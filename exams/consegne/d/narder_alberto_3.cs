// Scrivi la funzione:
// List<string> DetectHardBrakings(List<(string Time, int SpeedKmh)> telemetry)
// Un ciclocomputer registra ogni minuto l'orario e la velocità in km/h.
// Una frenata brusca si verifica quando la velocità di una rilevazione diminuisce di almeno 15 km/h rispetto alla rilevazione immediatamente precedente
// (ovvero precedente - corrente >= 15).
// La funzione restituisce la lista di tutti gli orari (Time) in cui si è verificata una frenata brusca, in ordine cronologico.
// Se la lista ha meno di 2 rilevazioni o non ci sono frenate brusche, restituisce una lista vuota.

List<(string Time, int SpeedKmh)> input = [("09:00", 30), ("09:01", 28), ("09:02", 10), ("09:03", 25), ("09:04", 10)];

List<string> DetectHardBrakings(List<(string Time, int SpeedKmh)> telemetry)
{
    List<string> hardBrakings = [];

    if (telemetry == null || telemetry.Count < 2)
        return hardBrakings;

    for (int i = 1; i < telemetry.Count; i++)
    {
        int previousSpeed = telemetry[i - 1].SpeedKmh;
        int currentSpeed = telemetry[i].SpeedKmh;

        if (previousSpeed - currentSpeed >= 15)
        {
            hardBrakings.Add(telemetry[i].Time);
        }
    }

    return hardBrakings;


}