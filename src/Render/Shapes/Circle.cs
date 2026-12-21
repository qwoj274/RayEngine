using Raylib_cs;
using System.Numerics;

namespace ConsoleApp.src.Render.Shapes
{
    internal class Circle(float radius, Color color) : AbstractShape
    {
        public override void Draw(Vector2 position)
        {
            Raylib.DrawCircleV(position, radius, color);
        }
    }
}
