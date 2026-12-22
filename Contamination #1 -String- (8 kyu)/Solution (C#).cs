public class Kata {
    public static string Contamination(string text, string character) {
        return string.IsNullOrEmpty(character) ? "" : new string(character[0], text.Length);
    }
}