using System.Text.RegularExpressions;

public class Kata {
    public static bool ValidateHello(string greetings) => Regex.IsMatch(greetings, "hello|ciao|salut|hallo|hola|ahoj|czesc", RegexOptions.IgnoreCase);
}