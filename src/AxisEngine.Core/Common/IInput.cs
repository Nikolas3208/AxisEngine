using AxisEngine.Mathematics;

namespace AxisEngine.Core.Common
{
    public interface IInput
    {
        public bool IsKeyDown(KeyCode keys);
        public bool IsKeyPressed(KeyCode key);
        public bool IsKeyRelissed(KeyCode key);

        public bool IsMouseButtonDown(MouseButtonCode button);
        public bool IsMouseButtonPressed(MouseButtonCode button);
        public bool IsBouseButtonRelissed(MouseButtonCode button);

        public Vector2 GetMousePosition();
        public Vector2 GetMousePositionDelta();

        public Vector2 GetMouseScroll();
        public Vector2 GetMouseScrollDelta();
    }
}
