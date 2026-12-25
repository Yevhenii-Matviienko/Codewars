using System;

public class Kata {
    public static int Multiply(int number) {
        int number_digits = Math.Abs(number).ToString().Length;
        return number * (int)Math.Pow(5, number_digits);
    }
}