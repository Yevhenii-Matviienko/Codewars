using System.Text.RegularExpressions;

public class Kata {
    public static bool ValidateUsr(string username)  {
        return (username != null) && (Regex.IsMatch(username, @"\A[a-z0-9_]{4,16}\z"));
    }
}