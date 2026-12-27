using System;

public class Kata {
    public static string Apple(object n) {
        long temperature = Convert.ToInt64(n);
        return (temperature * temperature > 1000) ? "It's hotter than the sun!!" : "Help yourself to a honeycomb Yorkie for the glovebox.";
    }
}