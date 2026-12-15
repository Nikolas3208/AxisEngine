using System.Diagnostics.CodeAnalysis;

namespace AxisEngine.Mathematics
{
    public struct Matrix4
    {
        public Vector4 Row1;
        public Vector4 Row2;
        public Vector4 Row3;
        public Vector4 Row4;

        public Vector4 Column1 => new Vector4(Row1.X, Row2.X, Row3.X, Row4.X);
        public Vector4 Column2 => new Vector4(Row1.Y, Row2.Y, Row3.Y, Row4.Y);
        public Vector4 Column3 => new Vector4(Row1.Z, Row2.Z, Row3.Z, Row4.Z);
        public Vector4 Column4 => new Vector4(Row1.W, Row2.W, Row3.W, Row4.W);

        public Matrix4(Vector4 row1, Vector4 row2, Vector4 row3, Vector4 row4)
        {
            Row1 = row1;
            Row2 = row2;
            Row3 = row3;
            Row4 = row4;
        }

        public Matrix4(float m11, float m12, float m13, float m14,
            float m21, float m22, float m23, float m24,
            float m31, float m32, float m33, float m34,
            float m41, float m42, float m43, float m44)
        {
            Row1 = new Vector4(m11, m12, m13, m14);
            Row2 = new Vector4(m21, m22, m23, m24);
            Row3 = new Vector4(m31, m32, m33, m34);
            Row4 = new Vector4(m41, m42, m43, m44);
        }

        public float[] GetData()
        {
            return
            [
                Row1.X, Row1.Y, Row1.Z, Row1.W,
                Row2.X, Row2.Y, Row2.Z, Row2.W,
                Row3.X, Row3.Y, Row3.Z, Row3.W,
                Row4.X, Row4.Y, Row4.Z, Row4.W
            ];
        }

        public override bool Equals([NotNullWhen(true)] object? obj)
        {
            if (obj is Matrix4 matrix)
            {
                return Row1.Equals(matrix.Row1) && Row2.Equals(matrix.Row2) && Row3.Equals(matrix.Row3)
                       && Row4.Equals(matrix.Row4);
            }

            return false;
        }

        public override string ToString() => $"({Row1}, {Row2}, {Row3}, {Row4})";

        public static Matrix4 CreateScale(Vector3 scale)
        {
            return new Matrix4(
                scale.X, 0, 0, 0,
                0, scale.Y, 0, 0,
                0, 0, scale.Z, 0,
                0, 0, 0, 1);
        }

        public static Matrix4 CreateRotationX(float angle)
        {
            return new Matrix4(
                1, 0, 0, 0,
                0, MathF.Cos(angle), MathF.Sin(angle), 0,
                0, -MathF.Sin(angle), MathF.Cos(angle), 0,
                0, 0, 0, 1);
        }

        public static Matrix4 CreateRotationY(float angle)
        {
            return new Matrix4(
                MathF.Cos(angle), 0, -MathF.Sin(angle), 0,
                0, 1, 0, 0,
                MathF.Sin(angle), 0, MathF.Cos(angle), 0,
                0, 0, 0, 1);
        }

        public static Matrix4 CreateRotationZ(float angle)
        {
            return new Matrix4(
                MathF.Cos(angle), MathF.Sin(angle), 0, 0,
                -MathF.Sin(angle), MathF.Cos(angle), 0, 0,
                0, 0, 1, 0,
                0, 0, 0, 1);
        }

        public static Matrix4 CreateTranslation(Vector3 position)
        {
            return new Matrix4(
                1, 0, 0, 0,
                0, 1, 0, 0,
                0, 0, 1, 0,
                position.X, position.Y, position.Z, 1);
        }

        public static Matrix4 CreatePerspectiveFieldOfView(
            float fov,
            float aspectRatio,
            float near,
            float far)
        {
            if (fov <= 0 || fov > MathF.PI)
                throw new ArgumentOutOfRangeException(
                    nameof(fov),
                    "Vertical FOV must be in range (0, PI]"
                );

            // Проверка соотношения сторон
            if (aspectRatio <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(aspectRatio),
                    "Aspect ratio must be > 0"
                );

            // Проверка плоскостей отсечения
            if (near <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(near),
                    "Near plane must be > 0"
                );

            if (far <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(far),
                    "Far plane must be > 0"
                );

            float halfNearPlaneHeight = near * MathF.Tan(fov * 0.5f);

            float bottom = -halfNearPlaneHeight;
            float top = halfNearPlaneHeight;

            float halfNearPlaneWidth = halfNearPlaneHeight * aspectRatio;
            float left = -halfNearPlaneWidth;
            float right = halfNearPlaneWidth;

            return CreatePerspectiveOffCenter(
                left,
                right,
                bottom,
                top,
                near,
                far);
        }

        public static Matrix4 CreatePerspectiveOffCenter(
            float left, float right, float bottom,
            float top, float near, float far)
        {
            if (near <= 0)
                throw new ArgumentOutOfRangeException(nameof(near), "Near plane must be > 0");

            if (far <= 0)
                throw new ArgumentOutOfRangeException(nameof(far), "Far plane must be > 0");

            if (near >= far)
                throw new ArgumentOutOfRangeException(nameof(near), "Near plane must be closer than far plane");

            float frustumWidth = right - left;
            float frustumHeight = top - bottom;
            float depthRange = far - near;

            float scaleX = (2.0f * near) / frustumWidth;
            float scaleY = (2.0f * near) / frustumHeight;

            float offsetX = (right + left) / frustumWidth;
            float offsetY = (top + bottom) / frustumHeight;

            float depthScale = -(far + near) / depthRange;
            float depthOffset = -(2.0f * far * near) / depthRange;

            return new Matrix4(
                scaleX, 0, 0, 0,
                0, scaleY, 0, 0,
                offsetX, offsetY, depthScale, -1,
                0, 0, depthOffset, 0);
        }

        public static Matrix4 CreateOrthographic(float width, float height, float depthNear, float depthFar)
        {
            CreateOrthographicOffCenter((0f - width) / 2f, width / 2f, (0f - height) / 2f, height / 2f, depthNear, depthFar, out var result);
            return result;
        }

        public static void CreateOrthographicOffCenter(float left, float right, float bottom, float top, float depthNear, float depthFar, out Matrix4 result)
        {
            result = Identity;
            float num = 1f / (right - left);
            float num2 = 1f / (top - bottom);
            float num3 = 1f / (depthFar - depthNear);
            result.Row1.X = 2f * num;
            result.Row2.Y = 2f * num2;
            result.Row3.Z = -2f * num3;
            result.Row4.X = (0f - (right + left)) * num;
            result.Row4.Y = (0f - (top + bottom)) * num2;
            result.Row4.Z = (0f - (depthFar + depthNear)) * num3;
        }

        public static Matrix4 LookAt(Vector3 eye, Vector3 target, Vector3 upInput)
        {
            Vector3 forward = Vector3.Normalize(eye - target);
            Vector3 right = Vector3.Normalize(Vector3.Cross(upInput, forward));
            Vector3 up = Vector3.Cross(forward, right);

            Vector3 t = new Vector3(
                -Vector3.Dot(right, eye),
                -Vector3.Dot(up, eye),
                -Vector3.Dot(forward, eye));

            //return new Matrix4(
            //    right.X, right.Y, right.Z, t.X,
            //    up.X, up.Y, up.Z, t.Y,
            //    forward.X, forward.Y, forward.Z, t.Z,
            //    0, 0, 0, 1);

            return new Matrix4(
                right.X, up.X, forward.X, 0,
                right.Y, up.Y, forward.Y, 0,
                right.Z, up.Z, forward.Z, 0,
                t.X, t.Y, t.Z, 1);
        }

        public static Matrix4 Multiply(Matrix4 left, Matrix4 right)
        {
            float m11 = Vector4.Dot(left.Row1, right.Column1);
            float m12 = Vector4.Dot(left.Row1, right.Column2);
            float m13 = Vector4.Dot(left.Row1, right.Column3);
            float m14 = Vector4.Dot(left.Row1, right.Column4);

            float m21 = Vector4.Dot(left.Row2, right.Column1);
            float m22 = Vector4.Dot(left.Row2, right.Column2);
            float m23 = Vector4.Dot(left.Row2, right.Column3);
            float m24 = Vector4.Dot(left.Row2, right.Column4);

            float m31 = Vector4.Dot(left.Row3, right.Column1);
            float m32 = Vector4.Dot(left.Row3, right.Column2);
            float m33 = Vector4.Dot(left.Row3, right.Column3);
            float m34 = Vector4.Dot(left.Row3, right.Column4);

            float m41 = Vector4.Dot(left.Row4, right.Column1);
            float m42 = Vector4.Dot(left.Row4, right.Column2);
            float m43 = Vector4.Dot(left.Row4, right.Column3);
            float m44 = Vector4.Dot(left.Row4, right.Column4);

            return new Matrix4(
                m11, m12, m13, m14,
                m21, m22, m23, m24,
                m31, m32, m33, m34,
                m41, m42, m43, m44);
        }

        public Matrix4 Transpose()
        {
            return new Matrix4(
                Row1.X, Row2.X, Row3.X, Row4.X,
                Row1.Y, Row2.Y, Row3.Y, Row4.Y,
                Row1.Z, Row2.Z, Row3.Z, Row4.Z,
                Row1.W, Row2.W, Row3.W, Row4.W);
        }

        public static Matrix4 Zero => new Matrix4(Vector4.Zero, Vector4.Zero, Vector4.Zero, Vector4.Zero);
        public static Matrix4 Identity => new Matrix4(Vector4.UnitX, Vector4.UnitY, Vector4.UnitZ, Vector4.UnitW);

        public static int SizeInBytes => Vector4.SizeInByte * 4;

        public static Matrix4 operator -(Matrix4 matrix)
            => new Matrix4(-matrix.Row1, -matrix.Row2, -matrix.Row3, -matrix.Row4);

        public static Matrix4 operator +(Matrix4 left, Matrix4 right)
            => new Matrix4(left.Row1 + right.Row1, left.Row2 + right.Row2, left.Row3 + right.Row3, left.Row4 + right.Row4);

        public static Matrix4 operator -(Matrix4 left, Matrix4 right)
            => new Matrix4(left.Row1 - right.Row1, left.Row2 - right.Row2, left.Row3 - right.Row3, left.Row4 - right.Row4);

        public static Matrix4 operator *(Matrix4 matrix, float value)
            => new Matrix4(matrix.Row1 * value, matrix.Row2 * value, matrix.Row3 * value, matrix.Row4 * value);

        public static Matrix4 operator *(Matrix4 left, Matrix4 right)
            => Multiply(left, right);

        public static Matrix4 operator /(Matrix4 matrix, float value)
            => new Matrix4(matrix.Row1 / value, matrix.Row2 / value, matrix.Row3 / value, matrix.Row4 / value);

        public static bool operator ==(Matrix4 left, Matrix4 right)
            => left.Equals(right);

        public static bool operator !=(Matrix4 left, Matrix4 right)
            => !left.Equals(right);
    }
}
