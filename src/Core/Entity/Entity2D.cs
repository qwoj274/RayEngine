using ConsoleApp.src.Render;
using System.Numerics;

namespace ConsoleApp.src.Core.Entity
{
    internal class Entity2D(IDrawable drawable) : BaseEntity
    {
        private IDrawable _drawable = drawable;
        private Vector2 _position;
        public Vector2 Position => _position;

        public override void Render()
        {
            _drawable.Draw(Position);
        }

        public override void Update() { }

        public void Move(Vector2 delta)
        {
            _position += delta;
        }

    }
}
