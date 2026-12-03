List<string> notes=["DO", "DO", "DO", "RE", "MI", "MI", "DO"];

List<(string Note, int Count)> CompressMelody(List<string> notes)
{
    List<(string Note, int Count)> result = [];
    int counter=0;
    for(int i=0; i < notes.Count; i++)
    {
        if (notes[i] == notes.Count(-1))
        {
            counter++;
            result.Add(notes[i]);
            result.Add(counter);
        }
    }
    return (result,counter);
}