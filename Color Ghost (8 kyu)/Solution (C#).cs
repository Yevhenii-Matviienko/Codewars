using System;

public class Ghost {
    private static readonly Random random = new Random();
    private readonly string color;

    public Ghost() {
        string[] colors = { "white", "yellow", "purple", "red" };
        color = colors[random.Next(colors.Length)];
    }
    public string GetColor() => color;
}