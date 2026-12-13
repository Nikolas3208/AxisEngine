using System.Diagnostics;
using static System.Net.Mime.MediaTypeNames;

namespace AxisEngine.Mathematics
{
    public struct Vector3
    {
        public static Vector3 Zero => new Vector3(0, 0, 0);
        public static Vector3 One => new Vector3(1, 1, 1);

        public static Vector3 UnitX => new Vector3(1, 0, 0);
        public static Vector3 UnitY => new Vector3(0, 1, 0);
        public static Vector3 UnitZ => new Vector3(0, 0, 1);

        public static int SizeInByte => sizeof(float) * 3;

        public float X { get; set; }
        public float Y { get; set; }
        public float Z { get; set; }

        public Vector3(float value)
        {
            X = value;
            Y = value;
            Z = value;
        }

        public Vector3(Vector3 vector)
        {
            X = vector.X;
            Y = vector.Y;
            Z = vector.Z;
        }

        public Vector3(Vector2 vector, float z = 0)
        {
            X = vector.X;
            Y = vector.Y;
            Z = z;
        }

        public Vector3(float x, float y, float z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        public override string ToString() => $"X: {X}, Y: {Y}, Z: {Z}";

        public static float Length(Vector3 vector)
            => MathF.Sqrt(vector.X * vector.X + vector.Y * vector.Y + vector.Z * vector.Z);

        public static float QuadraticLength(Vector3 vector) =>
            vector.X * vector.X + vector.Y * vector.Y + vector.Z * vector.Z;

        public static Vector3 Normalize(Vector3 vector)
        {
            float length = Vector3.Length(vector);
            float x = vector.X / length;
            float y = vector.Y / length;
            float z = vector.Z / length;

            return new Vector3(x, y, z);
        }

        public static float Dot(Vector3 left, Vector3 right)
        {
            return left.X * right.X + left.Y * right.Y + left.Z * right.Z;
        }

        public static Vector3 Cross(Vector3 left, Vector3 right)
        {
            float x = left.Y * right.Z - left.Z * right.Y;
            float y = left.Z * right.X - left.X * right.Z;
            float z = left.X * right.Y - left.Y * right.X;

            return new Vector3(x, y, z);
        }

        public static Vector3 CreateDirection(Vector3 vector)
        {
            Vector3 result = Vector3.Zero;

            float pitch = MathHelp.DegreesToRadians(vector.X);
            float yaw = MathHelp.DegreesToRadians(vector.Y);

            result.X = MathF.Cos(pitch) * MathF.Cos(yaw);
            result.Y = MathF.Sin(pitch);
            result.Z = MathF.Cos(pitch) * MathF.Sin(yaw);

            return result;
        }

        public static Vector3 Lerp(Vector3 a, Vector3 b, float amount)
        {
            return a + (b - a) * amount;
        }

        public static Vector3 operator -(Vector3 vector)
            => new Vector3(-vector.X, -vector.Y, -vector.Z);

        public static Vector3 operator +(Vector3 left, Vector3 right)
            => new Vector3(left.X + right.X, left.Y + right.Y, left.Z + right.Z);

        public static Vector3 operator -(Vector3 left, Vector3 right)
            => new Vector3(left.X - right.X, left.Y - right.Y, left.Z - right.Z);

        public static Vector3 operator *(Vector3 vector, float scalar)
            => new Vector3(vector.X * scalar, vector.Y * scalar, vector.Z * scalar);

        public static Vector3 operator /(Vector3 vector, float scalar)
            => new Vector3(vector.X / scalar, vector.Y / scalar, vector.Z / scalar);
    }
}