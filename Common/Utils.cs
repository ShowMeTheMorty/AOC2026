
public static class Utils {
  public static IEnumerable<T> DeserialiseInput<T> (int day, int part, Func<string, T> parseOperation) {
    string relPath = $"./Inputs/{day}.{part}.txt";
    IEnumerable<string> lines = File.ReadAllLines(Path.GetFullPath(relPath));

    return lines.Select(parseOperation);
  }
}
