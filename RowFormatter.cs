static class RowFormatter
{
    // Условие: README.md, пункт 2.
    public static string FormatRow(string line)
    {
       string[] parts = line.Split(';');
        if (parts.Length != 5)
            throw new FormatException($"полей {parts.Length}, а нужно 5");

        string team = parts[0].Trim();
        string members = parts[1].Trim();

        int s1 = ScoreParser.ParseScore(parts[2]);
        int s2 = ScoreParser.ParseScore(parts[3]);
        int s3 = ScoreParser.ParseScore(parts[4]);

        double average = (s1 + s2 + s3) / 3.0;
        int rounded = (int)Math.Round(average, MidpointRounding.AwayFromZero);

        return $"Команда {team} ({members}): {rounded}";
    }
}
