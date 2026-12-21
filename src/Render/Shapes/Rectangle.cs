using Raylib_cs;
using System.Numerics;

namespace ConsoleApp.src.Render.Shapes
{
    internal class Rectangle(Vector2 size, Color color) : AbstractShape
    {
        public Vector2 Size { get; private set; } = size;
        public Color Color { get; private set; } = color;

        public override void Draw(Vector2 position)
        {
            Raylib.DrawRectangleV(position, Size, Color);
        }
    }
}
