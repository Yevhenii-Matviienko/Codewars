namespace Solution {
    using System;

    public class TwiceAsOldSolution {
        public static int TwiceAsOld(int dadYears, int sonYears) {
            return Math.Abs(dadYears - 2 * sonYears);
        }
    }
}