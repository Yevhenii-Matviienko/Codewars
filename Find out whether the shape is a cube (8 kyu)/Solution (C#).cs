namespace CubeCheck {
    public class CubeChecker {
        public bool IsCube(double volume, double side) {
            return (side > 0) && (volume > 0) && (side * side * side == volume);
        }
    }
}