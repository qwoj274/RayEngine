using ConsoleApp.src.Render.Shapes;

namespace ConsoleApp.src.Core.Entity
{
    internal class TestEntity(Circle circle) : Entity2D(circle)
    {
        public override void Update()
        {
            Move(new(1, 2));
        }
    }
}
