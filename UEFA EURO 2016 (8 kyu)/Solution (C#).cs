public class Kata {
    public static string UefaEuro2016(string[] teams, int[] scores) {
        string result = (scores[0] == scores[1]) ? "teams played draw." : $"{(scores[0] > scores[1] ? teams[0] : teams[1])} won!";
        return $"At match {teams[0]} - {teams[1]}, {result}";
    }
}