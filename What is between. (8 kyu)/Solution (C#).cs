public class Kata {
    public static int[] Between(int a, int b) {
        int[] result = new int[b - a + 1];
        for (int index = 0; index < result.Length; index++) {
            result[index] = a + index;
        }
        return result;
    }
}