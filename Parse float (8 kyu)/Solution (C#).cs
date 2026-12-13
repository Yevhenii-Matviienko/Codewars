using System;
using System.Globalization;

public class Kata {
    public static double? ParseF(object s = null) {
        if (s == null || s is bool) {
            return null;
        }
        try {
            return Convert.ToDouble(s, CultureInfo.InvariantCulture);
        }
        catch (Exception) {
            return null;
        }
    }
}