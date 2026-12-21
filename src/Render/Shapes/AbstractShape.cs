using System.Numerics;

namespace ConsoleApp.src.Render.Shapes
{
    internal abstract class AbstractShape : IDrawable
    {
        public abstract void Draw(Vector2 position);
    }
}
