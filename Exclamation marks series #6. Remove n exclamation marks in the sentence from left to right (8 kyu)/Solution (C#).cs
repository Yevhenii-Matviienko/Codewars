using System.Text.RegularExpressions;

public class Kata {
    public static string Remove(string s, int n) {
        return new Regex("!").Replace(s, "", n);
    }
}