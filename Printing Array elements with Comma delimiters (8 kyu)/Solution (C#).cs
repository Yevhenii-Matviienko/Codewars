using System.Linq;

public class Kata {
    public static string PrintArray(object[] array) {
        return string.Join(",", array.Select(element => element is object[] inner_array ? PrintArray(inner_array) : element));
    }
}