namespace knightmoves;
public class Speech
{   
    public const string Quote = "...ask not what your country can do for you — ask what you can do for your country.";

    public string PrintLengthAndTwentySecondLetter()
    {
        int length = Quote.Length;
        char twentySecond = Quote[21];

        return $"{length} {twentySecond}";
    }
}

//should return a string that contains the length of Quote and the twenty-second character in the Quote from the method named PrintLengthAndTwentySecondLetter