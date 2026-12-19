using System.Text.RegularExpressions;

public class Kata {
    public static bool ValidateCode(uint code) {
        return Regex.IsMatch(code.ToString(), "^[123]");
    }
}