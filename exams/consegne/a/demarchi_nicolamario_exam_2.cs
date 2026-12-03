List<string> Input = ["DO", "DO", "DO", "RE", "MI", "MI", "DO"];

List<(string,int)> result = CompressMelody(Input);
Console.WriteLine(string.Join("\n" , result));

List<(string Note, int Count)> CompressMelody(List<string> notes)
{
    List<(string Note, int Count)> result = [];
    int c = 1;
    for(int i = 0; i<notes.Count()-1; i++)
    {
       if(notes[i+1] == notes[i])
        {
            c++;
            if(notes.Count()-1 == i)
            {
                result.Add((notes[i],c));
            }
        }
        else
        {
            result.Add((notes[i],c));
            c = 1;
        }
        if(i+1 == notes.Count() - 1)
        {
            result.Add((notes[i+1],c));
        }
    }
    return result;
}