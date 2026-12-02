public static class Utils {
  public static IEnumerable<T> DeserialiseInputLines<T> (string name, Func<string, T> parseOperation) {
    string relPath = $"./Inputs/{name}.txt";
    IEnumerable<string> lines = File.ReadAllLines(Path.GetFullPath(relPath));

    return lines.Select(parseOperation);
  }

  public static string ReadInput(string name) => 
    File.ReadAllText(Path.GetFullPath($"./Inputs/{name}.txt")).Replace("\n", "");
}

