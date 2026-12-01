
public static class Utils {
  public static IEnumerable<T> DeserialiseInput<T> (int inputFileIndex, Func<string, T> parseOperation) {
    string relPath = $"./input/{inputFileIndex}.txt";
    IEnumerable<string> lines = File.ReadAllLines(Path.GetFullPath(relPath));

    return lines.Select(parseOperation);
  }
}
