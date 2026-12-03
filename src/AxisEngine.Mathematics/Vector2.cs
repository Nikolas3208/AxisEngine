using System.Diagnostics.CodeAnalysis;

namespace AxisEngine.Mathematics
{
    public struct Vector2
    {
        public static Vector2 Zero => new Vector2(0, 0);
        public static Vector2 One => new Vector2(1, 1);

        public static Vector2 UnitX => new Vector2(1, 0);
        public static Vector2 UnitY => new Vector2(0, 1);

        public static int SizeInByte => sizeof(float) * 2;

        public float X { get; set; }
        public float Y { get; set; }

        public Vector2(float value)
        {
            X = value;
            Y = value;
        }

        public Vector2(Vector2 vector)
        {
            X = vector.X;
            Y = vector.Y;
        }

        public Vector2(float x, float y)
        {
            X = x;
            Y = y;
        }

        public override bool Equals([NotNullWhen(true)] object? obj)
        {
            if (obj is Vector2 vector)
            {
                return X == vector.X && Y == vector.Y;
            }

            return false;
        }

        public override string ToString() => $"X: {X}, Y: {Y}";

        public static float Length(Vector2 vector)
            => MathF.Sqrt(vector.X * vector.X + vector.Y * vector.Y);

        public static float QuadraticLength(Vector2 vector) =>
            vector.X * vector.X + vector.Y * vector.Y;

        public static Vector2 Normalize(Vector2 vector)
        {
            float length = Vector2.Length(vector);
            float x = vector.X / length;
            float y = vector.Y / length;

            return new Vector2(x, y);
        }

        public static float Dot(Vector2 left, Vector2 right)
        {
            return left.X * right.X + left.Y * right.Y;
        }

        public static float Cross(Vector2 left, Vector2 right)
        {
            return left.X * right.Y - left.Y * right.X;
        }
        public static Vector2 operator -(Vector2 vector)
            => new Vector2(-vector.X, -vector.Y);

        public static Vector2 operator +(Vector2 left, Vector2 right)
            => new Vector2(left.X + right.X, left.Y + right.Y);

        public static Vector2 operator -(Vector2 left, Vector2 right)
            => new Vector2(left.X - right.X, left.Y - left.Y);

        public static Vector2 operator *(Vector2 vector, float scalar)
            => new Vector2(vector.X * scalar, vector.Y * scalar);

        public static Vector2 operator /(Vector2 vector, float scalar)
            => new Vector2(vector.X / scalar, vector.Y / scalar);
    }
}
