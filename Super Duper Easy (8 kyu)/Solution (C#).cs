using System.Globalization;

public class Kata {
    public static string Problem(string a) {
        if (!double.TryParse(a, NumberStyles.Float, CultureInfo.InvariantCulture, out double number)) {
            return "Error";
        }
        return (number * 50 + 6).ToString(CultureInfo.InvariantCulture);
    }
}