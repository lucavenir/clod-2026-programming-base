List<(string Action, bool Succeeded, int Points)> actions = [
  ("Jump", true, 100),   // Streak: 1, +100 -> Tot: 100, Max: 1
  ("Slash", true, 100),  // Streak: 2, +200 -> Tot: 300, Max: 2
  ("Dodge", false, 150), // Streak: 0, +0   -> Tot: 300, Max: 2
  ("Hit", true, 200)     // Streak: 1, +200 -> Tot: 500, Max: 2
];

var finalScore = ComputePlayerScore2(actions);
Console.WriteLine(finalScore);

(int TotalScore, int MaxStreak) ComputePlayerScore2(
    List<(string Action, bool Succeeded, int Points)> input
)
{
    var (CurrentStreak, ScoreSum, MaxStreak) = input
        .Aggregate(
            (CurrentStreak: 0, ScoreSum: 0, MaxStreak: 0),
            (acc, item) =>
            {
                if (item.Succeeded)
                {
                    // aumento lo streak
                    var streak = acc.CurrentStreak + 1;
                    // calcolo il punteggio fatto in questa azione
                    var sum = acc.ScoreSum + item.Points * streak;
                    // aggiorno max streak se currentstreak > di lui
                    var maxStreak = acc.MaxStreak;
                    if (streak > acc.MaxStreak)
                    {
                        maxStreak = streak;
                    }
                    return (streak, sum, maxStreak);
                }
                else
                {
                    return (0, acc.ScoreSum, acc.MaxStreak);
                }
            }
        )
        ;
    return (ScoreSum, MaxStreak);
}

(int TotalScore, int MaxStreak) ComputePlayerScore(
    List<(string Action, bool Succeeded, int Points)> input
)
{
    var (ScoreSum, CurrentStreak, MaxStreak) = (0, 0, 0);
    foreach (var item in input)
    {
        if (item.Succeeded)
        {
            // aumento lo streak
            CurrentStreak++;
            // calcolo il punteggio fatto in questa azione
            ScoreSum += item.Points * CurrentStreak;
            // aggiorno max streak se currentstreak > di lui
            if (CurrentStreak > MaxStreak)
            {
                MaxStreak = CurrentStreak;
            }
        }
        else
        {
            CurrentStreak = 0;
        }
    }

    return (ScoreSum, MaxStreak);
}