// Test-only stand-in for the data catalog's colour field; no Unity rendering is tested.
namespace UnityEngine
{
    public struct Color
    {
        public Color(float r, float g, float b) { }
        public static Color white => new Color(1f, 1f, 1f);
    }
}
