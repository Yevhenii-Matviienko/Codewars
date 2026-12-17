using System;

public class Kata {
    public static int CloseCompare(double a, double b, double margin = 0) {
        if (Math.Abs(a - b) <= margin) {
            return 0;
        }
        return a < b ? -1 : 1;
    }
}