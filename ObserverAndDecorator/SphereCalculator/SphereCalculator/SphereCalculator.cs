namespace Sphere
{
    public static class SphereCalculator
    {
        public static double CalculateSurfaceArea(double radius)
        {
            return 4 * Math.PI * Math.Pow(radius, 2);
        }

        public static double CalculateVolume(double radius)
        {
            return (4.0 / 3.0) * Math.PI * Math.Pow(radius, 3);
        }
    }
}
