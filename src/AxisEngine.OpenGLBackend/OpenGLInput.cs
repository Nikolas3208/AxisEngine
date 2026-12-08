using AxisEngine.Core.Common;
using AxisEngine.Mathematics;
using OpenTK.Windowing.GraphicsLibraryFramework;

namespace AxisEngine.OpenGLBackend
{
    public class OpenGLInput : IInput
    {

        private readonly KeyboardState _keyboardState;
        private readonly MouseState _mouseState;


        public OpenGLInput(KeyboardState keyboardState, MouseState mouseState)
        {
            _keyboardState = keyboardState;
            _mouseState = mouseState;
        }

        private static Keys MapKeyToOpenTk(KeyCode key) => key switch
        {
            KeyCode.A => Keys.A,
            KeyCode.B => Keys.B,
            KeyCode.C => Keys.C,
            KeyCode.D => Keys.D,
            KeyCode.E => Keys.E,
            KeyCode.F => Keys.F,
            KeyCode.G => Keys.G,
            KeyCode.I => Keys.I,
            KeyCode.H => Keys.H,
            KeyCode.J => Keys.J,
            KeyCode.K => Keys.K,
            KeyCode.L => Keys.L,
            KeyCode.M => Keys.M,
            KeyCode.N => Keys.N,
            KeyCode.O => Keys.O,
            KeyCode.P => Keys.P,
            KeyCode.Q => Keys.Q,
            KeyCode.R => Keys.R,
            KeyCode.S => Keys.S,
            KeyCode.T => Keys.T,
            KeyCode.U => Keys.U,
            KeyCode.V => Keys.V,
            KeyCode.W => Keys.W,
            KeyCode.X => Keys.X,
            KeyCode.Y => Keys.Y,
            KeyCode.Z => Keys.Z,
            KeyCode.Num1 => Keys.D1,
            KeyCode.Num2 => Keys.D2,
            KeyCode.Num3 => Keys.D3,
            KeyCode.Num4 => Keys.D4,
            KeyCode.Num5 => Keys.D5,
            KeyCode.Num6 => Keys.D6,
            KeyCode.Num7 => Keys.D7,
            KeyCode.Num8 => Keys.D8,
            KeyCode.Num9 => Keys.D9,
            KeyCode.Num0 => Keys.D0,
            KeyCode.Space => Keys.Space,
            KeyCode.Escape => Keys.Escape,
            KeyCode.Enter => Keys.Enter,
            KeyCode.LeftShift => Keys.LeftShift,
            KeyCode.LeftCtrl => Keys.LeftControl,
            _ => Keys.Unknown
        };

        private static MouseButton MapButtonToOpenTk(MouseButtonCode button) => button switch
        {
            MouseButtonCode.Left => MouseButton.Left,
            MouseButtonCode.Right => MouseButton.Right,
            MouseButtonCode.Middle => MouseButton.Middle,
            _ => MouseButton.Last
        };

        public bool IsKeyDown(KeyCode key)
        {
            return _keyboardState.IsKeyDown(MapKeyToOpenTk(key));
        }

        public bool IsKeyPressed(KeyCode key)
        {
            return _keyboardState.IsKeyPressed(MapKeyToOpenTk(key));
        }

        public bool IsKeyRelissed(KeyCode key)
        {
            return _keyboardState.IsKeyReleased(MapKeyToOpenTk(key));
        }

        public bool IsMouseButtonDown(MouseButtonCode button)
        {
            return _mouseState.IsButtonDown(MapButtonToOpenTk(button));
        }

        public bool IsMouseButtonPressed(MouseButtonCode button)
        {
            return _mouseState.IsButtonPressed(MapButtonToOpenTk(button));
        }
        public bool IsBouseButtonRelissed(MouseButtonCode button)
        {
            return _mouseState.IsButtonReleased(MapButtonToOpenTk(button));
        }



        public Vector2 GetMousePosition()
        {
            return new Vector2(_mouseState.Position.X, _mouseState.Position.Y);
        }
        public Vector2 GetMousePositionDelta()
        {
            return new Vector2(_mouseState.Delta.X, _mouseState.Delta.Y);
        }


        public Vector2 GetMouseScroll()
        {
            return new Vector2(_mouseState.Scroll.X, _mouseState.Scroll.Y);
        }

        public Vector2 GetMouseScrollDelta()
        {
            return new Vector2(_mouseState.ScrollDelta.X, _mouseState.ScrollDelta.Y);
        }
    }
}
