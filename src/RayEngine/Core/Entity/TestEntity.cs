using RayEngine.Render.Shapes;

namespace RayEngine.Core.Entity
{
    internal class TestEntity(Circle circle) : Entity2D(circle)
    {
        public override void Update()
        {
            Move(new(1, 2));
        }
    }
}
