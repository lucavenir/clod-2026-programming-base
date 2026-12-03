// Scrivi la funzione:
// List<string> EvaluateEspressoShots(List<(int Seconds, int GramsOut, int TempCelsius)> shots)
// La funzione riceve una lista di estrazioni di caffè espresso e restituisce una nuova lista di etichette di valutazione, nello stesso ordine,
// applicando le seguenti regole in ordine di priorità:
// Se Seconds <= 0 oppure GramsOut <= 0 oppure TempCelsius < 70 oppure TempCelsius > 105 → "INVALID".
// Se TempCelsius < 88 oppure TempCelsius > 96 → "BAD_TEMP".
// Se Seconds < 22 oppure GramsOut < 25 → "UNDER_EXTRACTED".
// Se Seconds > 32 oppure GramsOut > 45 → "OVER_EXTRACTED".
// In tutti gli altri casi → "JUST PERFECT".

List<string> EvaluateEspressoShots(List<(int Seconds, int GramsOut, int TempCelsius)> shots)

{
    foreach(var element in shots)
    {
        if(element.Seconds <= 0 || element.GramsOut <= 0 || element.TempCelsius < 70 || element.TempCelsius > 105)
        
            return "INVALID";
        
        if(element.TempCelsius < 88 || element.TempCelsius > 96)
        
            return "BAD_TEMP";
        
        if(element.Seconds < 22 || element.GramsOut < 25)
        
            return "UNDER_EXTRACTED";
        
        if(element.Seconds > 32 || element.GramsOut > 45)
        
            return "OVER_EXTRACTED";
        
        else
        {
            return "JUST_PERFECT";
        }

    }
}

    