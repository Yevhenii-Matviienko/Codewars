using System.Text.RegularExpressions;

public static class Kata {
    public static bool Digit(this string s) {
        return (s != null) && (Regex.IsMatch(s, @"\A[0-9]\z"));
    }
}