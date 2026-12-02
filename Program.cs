Answer<Day1>(DayPart.Part1);

static void Answer<TDay> (DayPart dayPart) where TDay : IPuzzle
{
  switch (dayPart)
  {
    case DayPart.Part1:
      Console.WriteLine(TDay.AnswerPart1());
      break;
    case DayPart.Part2:
    default:
      Console.WriteLine(TDay.AnswerPart2());
      break;
  }
}

enum DayPart {
  Part1,
  Part2,
}

