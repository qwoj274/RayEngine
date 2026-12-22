using System.Numerics;

namespace RayEngine.Render.Shapes
{
    internal abstract class AbstractShape : IDrawable
    {
        public abstract void Draw(Vector2 position);
    }
}
