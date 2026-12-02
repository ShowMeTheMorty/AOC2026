public class Day2 : IPuzzle
{
    public static string AnswerPart1()
    {
       string input = Utils.ReadInput("2"); 
       string sequence = "roygbv";
       int travelDistance = 0;

       for (
          int sequencePosition = 0, cursorPosition = 0; 
          cursorPosition < input.Length; 
          cursorPosition++
        ) {
         char searchChar = input[cursorPosition];
         int sequenceIndexOfChar = sequence.IndexOf(searchChar);
         if (sequenceIndexOfChar == -1) {
           Console.WriteLine(searchChar);
           throw new Exception();
         }

         if (sequenceIndexOfChar <= sequencePosition) 
         {
           travelDistance += sequence.Length;
         }

         travelDistance += sequenceIndexOfChar - sequencePosition;
         sequencePosition = sequenceIndexOfChar;
       }

       return travelDistance.ToString();
    }

    string DistanceMaxInput(string input)
    {
      

    }

    public static string AnswerPart2()
    {
       string input = Utils.ReadInput("2");

       input = DistanceMaxInput(input);
       string sequence = "roygbv";
       int travelDistance = 0;

       for (
          int sequencePosition = 0, cursorPosition = 0; 
          cursorPosition < input.Length; 
          cursorPosition++
        ) {
         char searchChar = input[cursorPosition];
         int sequenceIndexOfChar = sequence.IndexOf(searchChar);
         if (sequenceIndexOfChar == -1) {
           Console.WriteLine(searchChar);
           throw new Exception();
         }

         if (sequenceIndexOfChar <= sequencePosition) 
         {
           travelDistance += sequence.Length;
         }

         travelDistance += sequenceIndexOfChar - sequencePosition;
         sequencePosition = sequenceIndexOfChar;

       return travelDistance.ToString();
    }
}
