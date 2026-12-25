static class ReportFile
{
    // Условие: README.md, пункт 3.
    public static List<string> Build(string[] lines)
    {
       var report = new List<string>();

        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i];
            if (string.IsNullOrWhiteSpace(line))
                continue;

            try
            {
                report.Add(RowFormatter.FormatRow(line));
            }
            catch (FormatException ex)
            {
                report.Add($"Строка {i + 1}: {ex.Message}");
            }
        }

        return report;
    }

    // Условие: README.md, пункт 4.
    public static bool Save(string path, List<string> report)
    {
      try
        {
            File.WriteAllLines(path, report);
            return true;
        }
        catch (IOException)
        {
        return false;
        }
    }
}
