using System.Text.RegularExpressions;

public class CodeWars {
    public static bool IsDigit(string s) => (s != null) && Regex.IsMatch(s, @"^\s*-?\d+(\.\d+)?\s*$");
}