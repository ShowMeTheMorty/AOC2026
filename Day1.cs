
public class Day1 : IPuzzle
{
    public static string AnswerPart1()
    {
      IEnumerable<int> itemIds = Utils.DeserialiseInputLines(
          "1.txt",
          int.Parse
          );

      Dictionary<int, int> itemIdCounts = itemIds
        .GroupBy(id => id)
        .ToDictionary(g => g.Key, g => g.Count());

      int[] top3Ids = itemIdCounts
        .OrderByDescending(kvp => kvp.Value)
        .Select(kvp => kvp.Key)
        .ToArray()[..3];
      Console.WriteLine(string.Join(", ", top3Ids));

      int mutiplied = top3Ids.Aggregate((acc, item) => acc * item);

      return mutiplied.ToString();
    }

    public static string AnswerPart2()
    {
      IEnumerable<int> itemIds = Utils.DeserialiseInputLines(
          "1.txt",
          int.Parse
          );

      Dictionary<int, int> itemIdCounts = itemIds
        .GroupBy(id => id)
        .ToDictionary(g => g.Key, g => g.Count());

      int[] top3Ids = itemIdCounts
        .OrderBy(kvp => kvp.Value)
        .Select(kvp => kvp.Key)
        .ToArray()[..3];
      Console.WriteLine(string.Join(", ", top3Ids));

      int mutiplied = top3Ids.Aggregate((acc, item) => acc * item);

      return mutiplied.ToString();
    }
}
