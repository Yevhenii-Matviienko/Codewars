using System.Linq;

public class GrassHopper {
    public static int FindAverage(int[] nums) {
        if (nums == null || nums.Length == 0) {
            return 0;
        }
        return nums.Sum() / nums.Length;
    }
}