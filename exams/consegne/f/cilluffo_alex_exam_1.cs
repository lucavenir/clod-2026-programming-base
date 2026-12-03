List<string> ClassifyCheeseBatches(List<(int AgingMonths, double HumidityPercent, bool HasDefects)> batches){

foreach(var item in batches){

if(item.AgingMonths < 0 && item.HumidityPercent <0 )


return "INVALID";
}


if(item.HumidityPercent > 100){

return"INVALID";
}

if(HasDefects == true){

return"REJECTED";
}




if (item.AgingMonths>=24)
{

if (item.HumidityPercent > 75 && item.HumidityPercent < 85)
{

return"RISERVA";
}
}



if (item.AgingMonths>=12)
{

return"STAGIONATO";
}

return "FRESCO";
}
