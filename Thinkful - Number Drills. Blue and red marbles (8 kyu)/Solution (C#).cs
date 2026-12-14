public static class BlueAndRedMarbles {
    public static double GuessBlue(uint blueStart, uint redStart, uint bluePulled, uint redPulled) {
        double blue_marbles_left = blueStart - bluePulled;
        double red_marbles_left = redStart - redPulled;
        return blue_marbles_left / (blue_marbles_left + red_marbles_left);
    }
}