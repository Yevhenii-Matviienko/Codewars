using System;

public static class Kata {
    public static int NearestSq(int n) {
        int square_root = (int)Math.Round(Math.Sqrt(n));
        return square_root * square_root;
    }
}