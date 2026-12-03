

Dictionary<string, double> FindLowStockBooks(Dictionary<string, (int CurrentCopies, int MaxCopies)> inventory){


var result = new Dictionary <string , double> ();

foreach (string item in Dictionary){

foreach (var libro in inventory)
    {

    if(inventory.MaxCopies >= 0)
        {
    
        
    var comparare = 0.25*libro.MaxCopies;

    var percentuale = 100.0*libro.CurrentCopies/libro.MaxCopies;

        if( comparare >= libro.CurrentCopies)
        {
            
            result[item] = percentuale;
            
            

        }


}

    }

}

return result;

}