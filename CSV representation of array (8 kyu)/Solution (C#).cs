using System.Linq;

public static class Kata {
    public static string ToCsvText(int[][] array) {
        return string.Join("\n", array.Select(list => string.Join(",", list)));
    }
}