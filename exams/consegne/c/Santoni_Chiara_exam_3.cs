List<string> BuildHardTrailsReport(List<string> trailNames, List<int> elevationGainsMeters, List<bool> isOpen)
{
    List<string, int> result = [];
    bool isOpen=true;
    {   
        if (isOpen && elevationGainsMeters >= 600)
            {
                if (elevationGainsMeters >= 1200)
                    {
                        trailNames+= "[EXPERT]" + elevationGainsMeters;
                    }
                    else if (elevationGainsMeters >= 800)
                    {
                        trailNames+= "[HARD]" + elevationGainsMeters; 
                    }
                    else
                    {
                        trailNames+= "[OK]" + elevationGainsMeters;
                    }
            }  
    }

    return result;
}

