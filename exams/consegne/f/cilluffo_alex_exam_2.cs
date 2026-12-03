int SimulateWaterTank(int capacityLiters, int initialLiters, List<int> dailyChanges){

int resto = 0;

if(dailyChanges == null) {

return 0;

}


foreach (var day in dailyChanges){

initialLiters=initialLiters+day;

if(initialLiters > capacityLiters){

resto = resto + (initialLiters-capacityLiters);

initialLiters=capacityLiters;

}

if(initialLiters<0){

initialLiters=0;


}


}

return resto;


}