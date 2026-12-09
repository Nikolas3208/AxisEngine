using AxisEngine.Mathematics;

namespace AxisEngine.Core.Common
{
    public class Input
    {
        private static IInput _input;
        private static bool _isComplate;

        public Input(IInput input)
        {
            if (!_isComplate)
            {
                _input = input;

                _isComplate = true;
            }
        }

        public static bool IsKeyDown(KeyCode key)
        {
            if (_input is null)
                return false;

            return _input.IsKeyDown(key);
        }

        public static bool IsKeyPressed(KeyCode key)
        {
            if (_input is null)
                return false;

            return _input.IsKeyPressed(key);
        }

        public static bool IsKeyRelissed(KeyCode key)
        {
            if (_input is null)
                return false;

            return _input.IsKeyRelissed(key);
        }

        public static bool IsMouseButtonDown(MouseButtonCode button)
        {
            if (_input is null)
                return false;

            return _input.IsMouseButtonDown(button);
        }

        public static bool IsMouseButtonPressed(MouseButtonCode button)
        {
            if (_input is null)
                return false;

            return _input.IsMouseButtonPressed(button);
        }

        public static bool IsBouseButtonRelissed(MouseButtonCode button)
        {
            if (_input is null)
                return false;

            return _input.IsBouseButtonRelissed(button);
        }


        public static Vector2 GetMousePosition()
        {
            if (_input is null)
                return Vector2.Zero;

            return _input.GetMousePosition();
        }

        public static Vector2 GetMousePositionDelta()
        {
            if (_input is null)
                return Vector2.Zero;

            return _input.GetMousePositionDelta();
        }

        public static Vector2 GetMouseScroll()
        {
            if (_input is null)
                return Vector2.Zero;

            return _input.GetMouseScroll();
        }

        public static Vector2 GetMouseScrollDelta()
        {
            if (_input is null)
                return Vector2.Zero;

            return _input.GetMouseScrollDelta();
        }
    }
}
