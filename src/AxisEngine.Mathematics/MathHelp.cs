using System.Diagnostics.Contracts;

namespace AxisEngine.Mathematics
{
    public static class MathHelp
    {
        public const float Pi = 3.1415927f;

        public const float PiOver2 = Pi / 2;

        public const float PiOver3 = Pi / 3;
        public const float PiOver4 = Pi / 4;
        public const float PiOver6 = Pi / 6;
        public const float TwoPi = 2 * Pi;
        public const float ThreePiOver2 = 3 * Pi / 2;
        public const float E = 2.7182817f;
        public const float Log10E = 0.4342945f;
        public const float Log2E = 1.442695f;
        public const float RadToDeg = 180.0f / MathF.PI;
        public const float DegToRad = MathF.PI / 180.0f;
        public const double RadToDegd = 180.0d / Math.PI;
        public const double DegToRadd = Math.PI / 180.0d;

        public static float DegreesToRadians(float degrees)
        {
            return degrees * DegToRad;
        }

        public static float RadiansToDegrees(float radians)
        {
            return radians * RadToDeg;
        }

        public static int Clamp(int value, int min, int max)
        {
            if (value < min)
                value = min;
            if (value > max)
                value = max;

            return value;
        }

        public static float Clamp(float value, float min, float max)
        {
            if (value < min)
                value = min;
            if (value > max)
                value = max;

            return value;
        }
    }
}
